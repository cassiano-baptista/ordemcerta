using OrdemCerta.Dominio.Ordens;

namespace OrdemCerta.Dominio.Fabricas;

public abstract class OrdemServicoFactory
{
    public abstract OrdemServico Criar(DadosOrdemServico dados);
}
