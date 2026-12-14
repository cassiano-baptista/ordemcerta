using OrdemCerta.Dominio.Ordens;

namespace OrdemCerta.Aplicacao.Contratos;

public interface IRepositorioOrdens
{
    void Adicionar(OrdemServico ordem);

    IReadOnlyList<OrdemServico> Listar();
}
