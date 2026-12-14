using OrdemCerta.Dominio.Ordens;

namespace OrdemCerta.Aplicacao.Priorizacao;

public sealed class PriorizacaoPorUrgencia : IEstrategiaPriorizacao
{
    public string Nome => "Urgência (prioridade, depois prazo)";

    public IReadOnlyList<OrdemServico> Ordenar(IEnumerable<OrdemServico> ordens)
    {
        return ordens.OrderByDescending(ordem => ordem.Prioridade)
            .ThenBy(ordem => ordem.Periodo.Prazo)
            .ToArray();
    }
}
