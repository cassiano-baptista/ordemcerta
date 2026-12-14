using OrdemCerta.Aplicacao;
using OrdemCerta.Aplicacao.Contratos;
using OrdemCerta.Dominio;

namespace OrdemCerta.Infraestrutura.OpenMeteo;

public sealed class LocalizacaoOpenMeteoAdapter : IServicoLocalizacao
{
    private readonly ClienteOpenMeteo _cliente;

    public LocalizacaoOpenMeteoAdapter(ClienteOpenMeteo cliente)
    {
        _cliente = cliente;
    }

    public async Task<IReadOnlyList<Localidade>> PesquisarAsync(string cidade)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(cidade);
        RespostaGeocodificacao resposta = await _cliente.PesquisarCidadesAsync(cidade.Trim());
        return resposta.Resultados?.Select(Converter).ToArray() ?? [];
    }

    private static Localidade Converter(LocalidadeOpenMeteo? resultado)
    {
        if (resultado is null || string.IsNullOrWhiteSpace(resultado.Nome)
            || resultado.CodigoPais != "BR" || resultado.Latitude is null || resultado.Longitude is null)
        {
            throw new FalhaIntegracaoException("A geocodificação retornou uma localidade brasileira inválida.");
        }

        try
        {
            var coordenadas = new Coordenadas(resultado.Latitude.Value, resultado.Longitude.Value);
            string nome = string.IsNullOrWhiteSpace(resultado.Estado)
                ? resultado.Nome : $"{resultado.Nome} / {resultado.Estado}";
            return new Localidade(nome, coordenadas);
        }
        catch (ArgumentException erro)
        {
            throw new FalhaIntegracaoException("A geocodificação retornou coordenadas inválidas.", erro);
        }
    }
}
