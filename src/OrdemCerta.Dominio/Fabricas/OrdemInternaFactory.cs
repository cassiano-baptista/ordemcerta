using OrdemCerta.Dominio.Ordens;

namespace OrdemCerta.Dominio.Fabricas;

public sealed class OrdemInternaFactory : OrdemServicoFactory
{
    public override OrdemServico Criar(DadosOrdemServico dados)
    {
        return new OrdemServicoInterna(dados);
    }
}
