using OrdemCerta.Aplicacao.Servicos;
using OrdemCerta.Dominio;
using OrdemCerta.Dominio.Fabricas;
using OrdemCerta.Dominio.Ordens;
using OrdemCerta.Infraestrutura.Persistencia;
using OrdemCerta.Testes.Apoio;

namespace OrdemCerta.Testes.Dominio;

public sealed class CriacaoOrdensTestes
{
    [Fact]
    public void FabricaInternaCriaProdutoInterno()
    {
        OrdemServicoFactory fabrica = new OrdemInternaFactory();
        OrdemServico ordem = fabrica.Criar(DadosTeste.Dados);

        Assert.IsType<OrdemServicoInterna>(ordem);
        Assert.Equal(TipoServico.Interno, ordem.Tipo);
        Assert.False(ordem.NecessitaPrevisao);
    }

    [Fact]
    public void FabricaExternaCriaProdutoExterno()
    {
        OrdemServicoFactory fabrica = new OrdemExternaFactory();
        OrdemServico ordem = fabrica.Criar(DadosTeste.Dados);

        Assert.IsType<OrdemServicoExterna>(ordem);
        Assert.Equal(TipoServico.Externo, ordem.Tipo);
        Assert.True(ordem.NecessitaPrevisao);
    }

    [Fact]
    public void CadastroUtilizaFabricaEPreservaDados()
    {
        var repositorio = new RepositorioOrdensEmMemoria();
        var cadastro = new ServicoCadastro(repositorio);
        DadosOrdemServico dados = DadosTeste.Dados;

        OrdemServico ordem = cadastro.Cadastrar(dados, new OrdemExternaFactory());

        Assert.Same(ordem, Assert.Single(repositorio.Listar()));
        Assert.Equal(dados.Descricao, ordem.Descricao);
        Assert.Equal(dados.Localidade, ordem.Localidade);
        Assert.Equal(dados.Periodo, ordem.Periodo);
        Assert.Equal(dados.Prioridade, ordem.Prioridade);
    }

    [Fact]
    public void CadaOrdemPossuiIdentificadorUnico()
    {
        OrdemServico primeira = new OrdemInternaFactory().Criar(DadosTeste.Dados);
        OrdemServico segunda = new OrdemExternaFactory().Criar(DadosTeste.Dados);

        Assert.True(primeira.Id > 0);
        Assert.True(segunda.Id > primeira.Id);
    }

    [Fact]
    public void RepositorioRejeitaMesmaOrdemDuasVezes()
    {
        var repositorio = new RepositorioOrdensEmMemoria();
        OrdemServico ordem = new OrdemInternaFactory().Criar(DadosTeste.Dados);
        repositorio.Adicionar(ordem);

        Assert.Throws<ArgumentException>(() => repositorio.Adicionar(ordem));
    }

    [Fact]
    public void ListagemNaoExpoeColecaoInternaDoRepositorio()
    {
        var repositorio = new RepositorioOrdensEmMemoria();
        IReadOnlyList<OrdemServico> listagem = repositorio.Listar();
        repositorio.Adicionar(new OrdemInternaFactory().Criar(DadosTeste.Dados));

        Assert.Empty(listagem);
        Assert.Single(repositorio.Listar());
    }
}
