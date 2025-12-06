using iBarber.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using System.Security.Claims;

namespace iBarber.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly AppDbContext _context;


        public HomeController(ILogger<HomeController> logger, AppDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        // GET: Home/Index
        public async Task<IActionResult> Index(int? filtroId, string periodo) // Removi o default "hoje" daqui para tratar dentro
        {
            if (!User.Identity.IsAuthenticated) return View();

            // Se o usuário não escolheu nada, padrão é "mes" para garantir que veja dados
            if (string.IsNullOrEmpty(periodo)) periodo = "mes";

            if (User.IsInRole("Admin") || User.IsInRole("Master"))
            {
                var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
                int.TryParse(userIdString, out int userId);

                var minhasBarbearias = await _context.Barbearias
                    .Where(b => User.IsInRole("Master") || b.AdminId == userId)
                    .ToListAsync();

                if (minhasBarbearias.Any())
                {
                    var idsParaConsultar = filtroId.HasValue
                        ? new List<int> { filtroId.Value }
                        : minhasBarbearias.Select(b => b.Id).ToList();

                    // 1. Definição do Período
                    DateTime dataInicio, dataFim;
                    var hoje = DateTime.Today;

                    switch (periodo.ToLower())
                    {
                        case "semana": // Últimos 7 dias
                            dataInicio = hoje.AddDays(-6);
                            dataFim = hoje.AddDays(1).AddTicks(-1);
                            break;
                        case "hoje":
                            dataInicio = hoje;
                            dataFim = hoje.AddDays(1).AddTicks(-1);
                            break;
                        case "mes": // Mês atual inteiro (do dia 1 até o último dia)
                        default:
                            dataInicio = new DateTime(hoje.Year, hoje.Month, 1);
                            dataFim = dataInicio.AddMonths(1).AddDays(-1).AddHours(23).AddMinutes(59);
                            break;
                    }

                    // 2. Busca TODOS os agendamentos
                    var todosAgendamentos = await _context.Agendamentos
                        .Include(a => a.Servico)
                        .Include(a => a.Profissional)
                        .ThenInclude(p => p.Barbearia)
                        .Where(a => a.DataHora >= dataInicio
                                 && a.DataHora <= dataFim
                                 && idsParaConsultar.Contains(a.Profissional.BarbeariaId))
                        .OrderBy(a => a.DataHora) // Importante ordenar para o gráfico
                        .ToListAsync();

                    // Filtra confirmados/concluídos
                    var agendamentosValidos = todosAgendamentos
                        .Where(a => a.Status != StatusAgendamento.Cancelado)
                        .ToList();

                    // 3. Preparação dos Gráficos (AQUI ESTÁ O SEGREDO DOS DADOS)
                    var labelsEvolucao = new List<string>();
                    var valoresEvolucao = new List<int>();

                    if (periodo == "hoje")
                    {
                        // Gráfico por Hora
                        for (int i = 8; i <= 20; i++) // Mostra das 8h às 20h fixo para ficar bonito
                        {
                            labelsEvolucao.Add($"{i}:00");
                            valoresEvolucao.Add(agendamentosValidos.Count(a => a.DataHora.Hour == i));
                        }
                    }
                    else
                    {
                        // Gráfico por Dia (Agrupa os dias que tem dados)
                        var grupoPorDia = agendamentosValidos
                            .GroupBy(a => a.DataHora.Date)
                            .OrderBy(g => g.Key);

                        // Se não tiver nenhum dado, cria um gráfico vazio mas com datas
                        if (!grupoPorDia.Any())
                        {
                            labelsEvolucao.Add(DateTime.Now.ToString("dd/MM"));
                            valoresEvolucao.Add(0);
                        }
                        else
                        {
                            foreach (var item in grupoPorDia)
                            {
                                labelsEvolucao.Add(item.Key.ToString("dd/MM"));
                                valoresEvolucao.Add(item.Count());
                            }
                        }
                    }

                    // Gráfico de Serviços
                    var topServicos = agendamentosValidos
                        .GroupBy(a => a.Servico.Nome)
                        .Select(g => new { Nome = g.Key, Qtd = g.Count() })
                        .OrderByDescending(x => x.Qtd)
                        .Take(5)
                        .ToList();

                    // 4. Montagem da ViewModel
                    var dashboard = new DashboardViewModel
                    {
                        AgendamentosRealizados = agendamentosValidos.Count,
                        FaturamentoTotal = agendamentosValidos.Sum(a => a.Servico.Preco),
                        TotalClientes = await _context.Usuarios.CountAsync(u => u.Perfil == Perfil.Cliente),
                        BarbeariaSelecionadaId = filtroId,
                        PeriodoSelecionado = periodo,
                        ListaBarbearias = new SelectList(minhasBarbearias, "Id", "Nome", filtroId),

                        // Dados das Tabelas
                        DesempenhoPorLoja = minhasBarbearias
                            .Where(b => idsParaConsultar.Contains(b.Id))
                            .Select(loja => new DesempenhoBarbearia
                            {
                                Nome = loja.Nome,
                                QtdAgendamentos = agendamentosValidos.Count(a => a.Profissional.BarbeariaId == loja.Id),
                                Faturamento = agendamentosValidos
                                    .Where(a => a.Profissional.BarbeariaId == loja.Id)
                                    .Sum(a => a.Servico.Preco)
                            }).OrderByDescending(d => d.Faturamento).ToList(),

                        TopProfissionais = agendamentosValidos
                            .GroupBy(a => new { a.Profissional.Nome, Barbearia = a.Profissional.Barbearia.Nome })
                            .Select(g => new TopProfissional
                            {
                                Nome = g.Key.Nome,
                                Barbearia = g.Key.Barbearia,
                                Qtd = g.Count(),
                                Total = g.Sum(a => a.Servico.Preco)
                            }).OrderByDescending(x => x.Total).Take(3).ToList(),

                        // DADOS DOS GRÁFICOS
                        GraficoEvolucaoLabels = labelsEvolucao,
                        GraficoEvolucaoValores = valoresEvolucao,
                        GraficoServicosLabels = topServicos.Select(s => s.Nome).ToList(),
                        GraficoServicosValores = topServicos.Select(s => s.Qtd).ToList(),

                        QtdConfirmados = todosAgendamentos.Count(a => a.Status == StatusAgendamento.Concluido || a.Status == StatusAgendamento.Confirmado),
                        QtdPendentes = todosAgendamentos.Count(a => a.Status == StatusAgendamento.Pendente),
                        QtdCancelados = todosAgendamentos.Count(a => a.Status == StatusAgendamento.Cancelado)
                    };

                    return View("Dashboard", dashboard);
                }
            }
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
