using OrdemCerta.Dominio;

namespace OrdemCerta.Aplicacao.Contratos;

public interface IServicoLocalizacao
{
    Task<IReadOnlyList<Localidade>> PesquisarAsync(string cidade);
}
