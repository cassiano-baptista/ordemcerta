using OrdemCerta.Aplicacao.Contratos;
using OrdemCerta.Dominio;

namespace OrdemCerta.ConsoleApp.Interface;

internal sealed class TelaPrevisao
{
    private readonly IServicoMeteorologico _servicoMeteorologico;
    private readonly SelecaoLocalidade _selecaoLocalidade;

    public TelaPrevisao(IServicoMeteorologico servicoMeteorologico, SelecaoLocalidade selecaoLocalidade)
    {
        _servicoMeteorologico = servicoMeteorologico;
        _selecaoLocalidade = selecaoLocalidade;
    }

    public async Task ExibirAsync()
    {
        Console.WriteLine("\nConsulta de previsão meteorológica");
        Localidade? localidade = await _selecaoLocalidade.SelecionarAsync();

        if (localidade is null)
        {
            return;
        }

        DateOnly data = LeituraConsole.LerData("Data da previsão", DateOnly.FromDateTime(DateTime.Today));
        ResultadoPrevisao resultado = await _servicoMeteorologico.ConsultarAsync(localidade, data);
        Console.WriteLine($"Previsão para {localidade.Nome}, {data:dd/MM/yyyy}:");
        ExibirResultado(resultado);
    }

    public static void ExibirResultado(ResultadoPrevisao resultado)
    {
        if (resultado.Previsao is null)
        {
            Console.WriteLine($"Avaliação meteorológica pendente / indisponível: {resultado.Motivo}");
            return;
        }

        Console.WriteLine($"Open-Meteo: probabilidade máxima diária de precipitação "
            + $"de {resultado.Previsao.ProbabilidadeChuva}% em {resultado.Previsao.Data:dd/MM/yyyy}.");
    }
}
