using OrdemCerta.Aplicacao.Contratos;
using OrdemCerta.Dominio.Ordens;

namespace OrdemCerta.ConsoleApp.Interface;

internal sealed class TelaListagem
{
    private readonly IRepositorioOrdens _repositorio;

    public TelaListagem(IRepositorioOrdens repositorio)
    {
        _repositorio = repositorio;
    }

    public Task ExibirAsync()
    {
        IReadOnlyList<OrdemServico> ordens = _repositorio.Listar();
        Console.WriteLine($"\nOrdens de serviço | {ordens.Count} cadastradas");

        foreach (OrdemServico ordem in ordens)
        {
            ApresentacaoOrdens.Exibir(ordem);
        }

        return Task.CompletedTask;
    }
}
