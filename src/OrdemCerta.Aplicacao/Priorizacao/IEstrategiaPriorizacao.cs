using OrdemCerta.Dominio.Ordens;

namespace OrdemCerta.Aplicacao.Priorizacao;

public interface IEstrategiaPriorizacao
{
    string Nome { get; }

    IReadOnlyList<OrdemServico> Ordenar(IEnumerable<OrdemServico> ordens);
}
