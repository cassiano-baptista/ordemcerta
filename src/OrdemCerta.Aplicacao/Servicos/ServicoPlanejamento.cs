using OrdemCerta.Aplicacao.Contratos;
using OrdemCerta.Aplicacao.Planejamento;
using OrdemCerta.Aplicacao.Priorizacao;
using OrdemCerta.Dominio;
using OrdemCerta.Dominio.Ordens;

namespace OrdemCerta.Aplicacao.Servicos;

public sealed class ServicoPlanejamento
{
    private readonly IRepositorioOrdens _repositorio;
    private readonly IServicoMeteorologico _servicoMeteorologico;

    public ServicoPlanejamento(IRepositorioOrdens repositorio, IServicoMeteorologico servicoMeteorologico)
    {
        _repositorio = repositorio;
        _servicoMeteorologico = servicoMeteorologico;
    }

    public async Task<PlanejamentoOrdens> GerarAsync(IEstrategiaPriorizacao estrategia)
    {
        var consultas = new Dictionary<(Coordenadas, DateOnly), ResultadoPrevisao>();
        var itens = new List<ItemPlanejamento>();
        IReadOnlyList<OrdemServico> ordens = estrategia.Ordenar(_repositorio.Listar());

        foreach (OrdemServico ordem in ordens)
        {
            itens.Add(await AvaliarAsync(ordem, consultas));
        }

        return new PlanejamentoOrdens(estrategia.Nome, itens.AsReadOnly());
    }

    private async Task<ItemPlanejamento> AvaliarAsync(OrdemServico ordem,
        Dictionary<(Coordenadas, DateOnly), ResultadoPrevisao> consultas)
    {
        if (!ordem.NecessitaPrevisao)
        {
            var resultadoInterna = ResultadoPrevisao.Indisponivel("Consulta dispensada.");
            return new ItemPlanejamento(ordem, ordem.AvaliarMeteorologia(resultadoInterna));
        }

        var chave = (ordem.Localidade.Coordenadas, ordem.Periodo.DataProgramada);

        if (!consultas.TryGetValue(chave, out ResultadoPrevisao? resultado))
        {
            resultado = await _servicoMeteorologico.ConsultarAsync(ordem.Localidade, ordem.Periodo.DataProgramada);
            consultas.Add(chave, resultado);
        }

        AvaliacaoMeteorologica avaliacao = ordem.AvaliarMeteorologia(resultado);

        return new ItemPlanejamento(ordem, avaliacao)
        {
            Previsao = avaliacao.Recomendacao == RecomendacaoMeteorologica.Pendente ? null : resultado.Previsao
        };
    }
}
