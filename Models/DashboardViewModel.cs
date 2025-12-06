using Microsoft.AspNetCore.Mvc.Rendering;

namespace iBarber.Models
{
    public class DashboardViewModel
    {
        public int AgendamentosRealizados { get; set; }
        public decimal FaturamentoTotal { get; set; }
        public int TotalClientes { get; set; }
        public int? BarbeariaSelecionadaId { get; set; }
        public string PeriodoSelecionado { get; set; } = "hoje";
        public SelectList ListaBarbearias { get; set; }
        public List<DesempenhoBarbearia> DesempenhoPorLoja { get; set; }
        public List<TopProfissional> TopProfissionais { get; set; }

        public List<string> GraficoEvolucaoLabels { get; set; } = new List<string>();
        public List<int> GraficoEvolucaoValores { get; set; } = new List<int>();

        public List<string> GraficoServicosLabels { get; set; } = new List<string>();
        public List<int> GraficoServicosValores { get; set; } = new List<int>();


        public int QtdConfirmados { get; set; }
        public int QtdCancelados { get; set; }
        public int QtdPendentes { get; set; }
    }

    public class DesempenhoBarbearia
    {
        public string Nome { get; set; }
        public int QtdAgendamentos { get; set; }
        public decimal Faturamento { get; set; }
    }

    public class TopProfissional
    {
        public string Nome { get; set; }
        public string Barbearia { get; set; }
        public int Qtd { get; set; }
        public decimal Total { get; set; }
    }
}