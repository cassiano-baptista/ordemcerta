using OrdemCerta.Dominio.Ordens;

namespace OrdemCerta.Dominio.Fabricas;

public sealed class OrdemExternaFactory : OrdemServicoFactory
{
    public override OrdemServico Criar(DadosOrdemServico dados)
    {
        return new OrdemServicoExterna(dados);
    }
}
