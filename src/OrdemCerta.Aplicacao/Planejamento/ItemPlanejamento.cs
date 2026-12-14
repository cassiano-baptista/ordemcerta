using OrdemCerta.Dominio;
using OrdemCerta.Dominio.Ordens;

namespace OrdemCerta.Aplicacao.Planejamento;

public sealed record ItemPlanejamento(OrdemServico Ordem, AvaliacaoMeteorologica Avaliacao)
{
    public PrevisaoMeteorologica? Previsao { get; init; }
}
