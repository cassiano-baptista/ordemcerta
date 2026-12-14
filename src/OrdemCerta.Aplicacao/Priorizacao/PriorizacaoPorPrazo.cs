using OrdemCerta.Dominio.Ordens;

namespace OrdemCerta.Aplicacao.Priorizacao;

public sealed class PriorizacaoPorPrazo : IEstrategiaPriorizacao
{
    public string Nome => "Prazo (prazo, depois prioridade)";

    public IReadOnlyList<OrdemServico> Ordenar(IEnumerable<OrdemServico> ordens)
    {
        return ordens.OrderBy(ordem => ordem.Periodo.Prazo)
            .ThenByDescending(ordem => ordem.Prioridade)
            .ToArray();
    }
}
