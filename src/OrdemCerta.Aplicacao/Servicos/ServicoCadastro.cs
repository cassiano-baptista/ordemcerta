using OrdemCerta.Aplicacao.Contratos;
using OrdemCerta.Dominio;
using OrdemCerta.Dominio.Fabricas;
using OrdemCerta.Dominio.Ordens;

namespace OrdemCerta.Aplicacao.Servicos;

public sealed class ServicoCadastro
{
    private readonly IRepositorioOrdens _repositorio;

    public ServicoCadastro(IRepositorioOrdens repositorio)
    {
        _repositorio = repositorio;
    }

    public OrdemServico Cadastrar(DadosOrdemServico dados, OrdemServicoFactory fabrica)
    {
        OrdemServico ordem = fabrica.Criar(dados);
        _repositorio.Adicionar(ordem);
        return ordem;
    }
}
