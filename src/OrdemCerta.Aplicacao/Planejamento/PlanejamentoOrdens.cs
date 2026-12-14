namespace OrdemCerta.Aplicacao.Planejamento;

public sealed record PlanejamentoOrdens(string Estrategia, IReadOnlyList<ItemPlanejamento> Itens);
