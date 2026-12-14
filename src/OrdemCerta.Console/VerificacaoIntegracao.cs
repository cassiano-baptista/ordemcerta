using OrdemCerta.Aplicacao;
using OrdemCerta.Aplicacao.Contratos;
using OrdemCerta.ConsoleApp.Interface;
using OrdemCerta.Dominio;

namespace OrdemCerta.ConsoleApp;

internal sealed class VerificacaoIntegracao
{
    private readonly IServicoLocalizacao _localizacao;
    private readonly IServicoMeteorologico _meteorologia;

    public VerificacaoIntegracao(IServicoLocalizacao localizacao, IServicoMeteorologico meteorologia)
    {
        _localizacao = localizacao;
        _meteorologia = meteorologia;
    }

    public async Task<int> ExecutarAsync()
    {
        Console.WriteLine("Verificação HTTP real, sem dados meteorológicos simulados.");
        string[] cidades = ["Rio de Janeiro", "Niterói", "Petrópolis", "São Paulo"];
        var resultados = new List<bool>();

        foreach (string cidade in cidades)
        {
            resultados.Add(await VerificarCidadeAsync(cidade));
        }

        return resultados.All(resultado => resultado) ? 0 : 1;
    }

    private async Task<bool> VerificarCidadeAsync(string cidade)
    {
        try
        {
            return await ConsultarCidadeAsync(cidade);
        }
        catch (FalhaIntegracaoException erro)
        {
            Console.WriteLine($"Verificação HTTP real falhou para {cidade}: {erro.Message}");
            return false;
        }
    }

    private async Task<bool> ConsultarCidadeAsync(string cidade)
    {
        Console.WriteLine($"\nCidade pesquisada: {cidade}");
        IReadOnlyList<Localidade> localidades = await _localizacao.PesquisarAsync(cidade);

        if (localidades.Count == 0)
        {
            Console.WriteLine("Geocodificação sem resultados.");
            return false;
        }

        Localidade localidade = localidades[0];
        Console.WriteLine($"Geocodificação: {localidades.Count} resultados; primeiro: {localidade.Nome}");
        Console.WriteLine($"Coordenadas: {localidade.Coordenadas.Latitude}; {localidade.Coordenadas.Longitude}");
        DateOnly amanha = DateOnly.FromDateTime(DateTime.Today).AddDays(1);
        ResultadoPrevisao resultado = await _meteorologia.ConsultarAsync(localidade, amanha);
        TelaPrevisao.ExibirResultado(resultado);
        return resultado.Previsao is not null;
    }
}
