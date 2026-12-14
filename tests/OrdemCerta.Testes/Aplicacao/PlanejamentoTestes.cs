using OrdemCerta.Aplicacao.Planejamento;
using OrdemCerta.Aplicacao.Priorizacao;
using OrdemCerta.Aplicacao.Servicos;
using OrdemCerta.Dominio;
using OrdemCerta.Dominio.Fabricas;
using OrdemCerta.Dominio.Ordens;
using OrdemCerta.Infraestrutura.Persistencia;
using OrdemCerta.Testes.Apoio;

namespace OrdemCerta.Testes.Aplicacao;

public sealed class PlanejamentoTestes
{
    [Fact]
    public async Task OrdensInternasDispensamQualquerConsultaExterna()
    {
        var repositorio = new RepositorioOrdensEmMemoria();
        repositorio.Adicionar(new OrdemInternaFactory().Criar(DadosTeste.Dados));
        var meteorologia = new ServicoMeteorologicoFake(ResultadoPrevisao.Indisponivel("Sem rede."));
        var servico = new ServicoPlanejamento(repositorio, meteorologia);

        PlanejamentoOrdens planejamento = await servico.GerarAsync(new PriorizacaoPorUrgencia());

        Assert.Empty(meteorologia.Consultas);
        Assert.Null(Assert.Single(planejamento.Itens).Previsao);
        Assert.Equal(RecomendacaoMeteorologica.NaoDependeDoClima,
            Assert.Single(planejamento.Itens).Avaliacao.Recomendacao);
    }

    [Fact]
    public async Task MesmasCoordenadasEDataCompartilhamConsultaMesmoComNomesDiferentes()
    {
        var repositorio = new RepositorioOrdensEmMemoria();
        var fabrica = new OrdemExternaFactory();
        repositorio.Adicionar(fabrica.Criar(DadosTeste.Dados));
        repositorio.Adicionar(fabrica.Criar(DadosTeste.Dados with
        {
            Localidade = new Localidade("Nome alternativo", new Coordenadas(-23.5475, -46.63611))
        }));
        var meteorologia = new ServicoMeteorologicoFake(DadosTeste.Previsao(60));
        var servico = new ServicoPlanejamento(repositorio, meteorologia);

        PlanejamentoOrdens planejamento = await servico.GerarAsync(new PriorizacaoPorUrgencia());

        Assert.Single(meteorologia.Consultas);
        Assert.Equal(DadosTeste.Data, meteorologia.Consultas[0].Data);
        Assert.Equal(2, planejamento.Itens.Count);
        Assert.All(planejamento.Itens,
            item => Assert.Equal(RecomendacaoMeteorologica.Reagendar, item.Avaliacao.Recomendacao));
    }

    [Fact]
    public async Task DatasDiferentesExigemConsultasSeparadas()
    {
        var repositorio = new RepositorioOrdensEmMemoria();
        var fabrica = new OrdemExternaFactory();
        repositorio.Adicionar(fabrica.Criar(DadosTeste.Dados));
        repositorio.Adicionar(fabrica.Criar(DadosTeste.Dados with
        {
            Periodo = new PeriodoAtendimento(DadosTeste.Data.AddDays(1), DadosTeste.Data.AddDays(5))
        }));
        var meteorologia = new ServicoMeteorologicoFake(DadosTeste.Previsao(20));

        await new ServicoPlanejamento(repositorio, meteorologia).GerarAsync(new PriorizacaoPorPrazo());

        Assert.Equal(new[] { DadosTeste.Data, DadosTeste.Data.AddDays(1) },
            meteorologia.Consultas.Select(consulta => consulta.Data));
    }

    [Fact]
    public async Task LocalidadesDiferentesRecebemPrevisoesERecomendacoesDiferentes()
    {
        var repositorio = new RepositorioOrdensEmMemoria();
        var fabrica = new OrdemExternaFactory();
        var rioDeJaneiro = new Localidade("Rio de Janeiro", new Coordenadas(-22.90642, -43.18223));
        repositorio.Adicionar(fabrica.Criar(DadosTeste.Dados));
        repositorio.Adicionar(fabrica.Criar(DadosTeste.Dados with
        {
            Localidade = rioDeJaneiro
        }));
        var meteorologia = new ServicoMeteorologicoFake(new Dictionary<Coordenadas, ResultadoPrevisao>
        {
            [DadosTeste.Dados.Localidade.Coordenadas] = DadosTeste.Previsao(20),
            [rioDeJaneiro.Coordenadas] = DadosTeste.Previsao(80)
        });

        PlanejamentoOrdens planejamento = await new ServicoPlanejamento(repositorio, meteorologia)
            .GerarAsync(new PriorizacaoPorPrazo());

        Assert.Equal(2, meteorologia.Consultas.Count);
        Assert.Equal(20, planejamento.Itens[0].Previsao?.ProbabilidadeChuva);
        Assert.Equal(80, planejamento.Itens[1].Previsao?.ProbabilidadeChuva);
        Assert.Equal(RecomendacaoMeteorologica.ManterProgramacao, planejamento.Itens[0].Avaliacao.Recomendacao);
        Assert.Equal(RecomendacaoMeteorologica.Reagendar, planejamento.Itens[1].Avaliacao.Recomendacao);
    }

    [Fact]
    public async Task FalhaECompartilhadaSomenteDentroDoMesmoPlanejamento()
    {
        var repositorio = new RepositorioOrdensEmMemoria();
        repositorio.Adicionar(DadosTeste.CriarOrdem(PrioridadeServico.Normal, 1));
        repositorio.Adicionar(DadosTeste.CriarOrdem(PrioridadeServico.Alta, 2));
        var meteorologia = new ServicoMeteorologicoFake(ResultadoPrevisao.Indisponivel("Tempo limite excedido."));
        var servico = new ServicoPlanejamento(repositorio, meteorologia);

        PlanejamentoOrdens primeira = await servico.GerarAsync(new PriorizacaoPorUrgencia());
        Assert.Single(meteorologia.Consultas);
        Assert.All(primeira.Itens,
            item => Assert.Equal(RecomendacaoMeteorologica.Pendente, item.Avaliacao.Recomendacao));

        await servico.GerarAsync(new PriorizacaoPorPrazo());
        Assert.Equal(2, meteorologia.Consultas.Count);
    }

    [Fact]
    public async Task TrocaDeEstrategiaMudaOrdenacaoNoMesmoServico()
    {
        var repositorio = new RepositorioOrdensEmMemoria();
        OrdemServico baixa = DadosTeste.CriarOrdem(PrioridadeServico.Baixa, 0);
        OrdemServico alta = DadosTeste.CriarOrdem(PrioridadeServico.Alta, 5);
        repositorio.Adicionar(baixa);
        repositorio.Adicionar(alta);
        var meteorologia = new ServicoMeteorologicoFake(DadosTeste.Previsao(20));
        var servico = new ServicoPlanejamento(repositorio, meteorologia);

        PlanejamentoOrdens urgencia = await servico.GerarAsync(new PriorizacaoPorUrgencia());
        PlanejamentoOrdens prazo = await servico.GerarAsync(new PriorizacaoPorPrazo());

        Assert.Same(alta, urgencia.Itens[0].Ordem);
        Assert.Same(baixa, prazo.Itens[0].Ordem);
        Assert.Equal(new PriorizacaoPorPrazo().Nome, prazo.Estrategia);
    }

    [Fact]
    public async Task NovaEstrategiaPodeSerUsadaSemModificarServico()
    {
        var repositorio = new RepositorioOrdensEmMemoria();
        OrdemServico primeira = DadosTeste.CriarOrdem(PrioridadeServico.Normal, 1);
        OrdemServico segunda = DadosTeste.CriarOrdem(PrioridadeServico.Normal, 2);
        repositorio.Adicionar(primeira);
        repositorio.Adicionar(segunda);
        var meteorologia = new ServicoMeteorologicoFake(DadosTeste.Previsao(20));

        PlanejamentoOrdens resultado = await new ServicoPlanejamento(repositorio, meteorologia)
            .GerarAsync(new EstrategiaInversaTeste());

        Assert.Equal(new[] { segunda, primeira }, resultado.Itens.Select(item => item.Ordem));
    }

    [Fact]
    public async Task PlanejamentoVazioNaoConsultaMeteorologia()
    {
        var meteorologia = new ServicoMeteorologicoFake(DadosTeste.Previsao(20));
        var servico = new ServicoPlanejamento(new RepositorioOrdensEmMemoria(), meteorologia);

        PlanejamentoOrdens resultado = await servico.GerarAsync(new PriorizacaoPorUrgencia());

        Assert.Empty(resultado.Itens);
        Assert.Empty(meteorologia.Consultas);
    }

    [Fact]
    public async Task PrevisaoRejeitadaPeloDominioNaoFicaDisponivelNoPlanejamento()
    {
        var repositorio = new RepositorioOrdensEmMemoria();
        OrdemServico ordem = DadosTeste.CriarOrdem(PrioridadeServico.Normal, 1);
        repositorio.Adicionar(ordem);
        var resultado = ResultadoPrevisao.Disponivel(new PrevisaoMeteorologica(DadosTeste.Data.AddDays(1), 80));
        var meteorologia = new ServicoMeteorologicoFake(resultado);
        var servico = new ServicoPlanejamento(repositorio, meteorologia);

        PlanejamentoOrdens planejamento = await servico.GerarAsync(new PriorizacaoPorUrgencia());

        ItemPlanejamento item = Assert.Single(planejamento.Itens);
        Assert.Equal(RecomendacaoMeteorologica.Pendente, item.Avaliacao.Recomendacao);
        Assert.Null(item.Previsao);
        Assert.Equal(ordem.AvaliarMeteorologia(resultado), item.Avaliacao);
        Assert.Equal(DadosTeste.Data, Assert.Single(meteorologia.Consultas).Data);
    }

    private sealed class EstrategiaInversaTeste : IEstrategiaPriorizacao
    {
        public string Nome => "Inversa, somente para teste de extensão";

        public IReadOnlyList<OrdemServico> Ordenar(IEnumerable<OrdemServico> ordens)
        {
            return ordens.Reverse().ToArray();
        }
    }
}
