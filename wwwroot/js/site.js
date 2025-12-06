
var disponibilidadeAtual = 0;

$(document).ready(function () {
    var disponibilidadeAtual = 0; 

    function carregarProfissionaisEServicos() {
        var barbeariaId = $barbearia.val();
        resetSelecoes();

        if (barbeariaId) {
            // Profissionais
            $.get('@Url.Action("GetProfissionaisPorBarbearia", "Agendamentos")', { barbeariaId: barbeariaId }, function (data) {
                $profissional.empty().append('<option value="">Selecione o Profissional</option>');
                if (data && data.length > 0) {
                    $.each(data, function (i, item) {
                        $profissional.append($('<option>', {
                            value: item.id,
                            text: item.nome,
                            'data-disp': item.disponibilidade 
                        }));
                    });
                    $profissional.prop('disabled', false);
                }
            });
        }
    }

    $profissional.change(function () {
        var selectedOption = $(this).find('option:selected');
        disponibilidadeAtual = selectedOption.data('disp');


        $dataSelecionada.val('');
        carregarHorarios();
    });

    $("#DataSelecionada").datepicker({
        dateFormat: "yy-mm-dd",
        minDate: 0,
        beforeShowDay: function (date) {
            if (!disponibilidadeAtual) return [false, ""];

            var jsDay = date.getDay();
            var enumFlag = Math.pow(2, jsDay);

            var isAvailable = (disponibilidadeAtual & enumFlag) !== 0;
            return [isAvailable, ""];
        },
        onSelect: function () {
            carregarHorarios(); 
        }
    });


    $barbearia.change(carregarProfissionaisEServicos);
});