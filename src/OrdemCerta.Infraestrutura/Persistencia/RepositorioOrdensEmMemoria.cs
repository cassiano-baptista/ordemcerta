using OrdemCerta.Aplicacao.Contratos;
using OrdemCerta.Dominio.Ordens;

namespace OrdemCerta.Infraestrutura.Persistencia;

public sealed class RepositorioOrdensEmMemoria : IRepositorioOrdens
{
    private readonly List<OrdemServico> _ordens = [];

    public void Adicionar(OrdemServico ordem)
    {
        ArgumentNullException.ThrowIfNull(ordem);

        if (_ordens.Any(existente => existente.Id == ordem.Id))
        {
            throw new ArgumentException("A ordem já está cadastrada.", nameof(ordem));
        }

        _ordens.Add(ordem);
    }

    public IReadOnlyList<OrdemServico> Listar()
    {
        return _ordens.ToArray();
    }
}
