using OrdemCerta.Aplicacao;

namespace OrdemCerta.ConsoleApp.Interface;

internal sealed class MenuPrincipal
{
    private readonly IReadOnlyDictionary<int, Func<Task>> _acoes;

    public MenuPrincipal(IReadOnlyDictionary<int, Func<Task>> acoes)
    {
        _acoes = acoes;
    }

    public async Task ExecutarAsync()
    {
        int opcao = LerOpcao();

        while (opcao != 0)
        {
            await ExecutarAcaoAsync(opcao);
            opcao = LerOpcao();
        }
    }

    private int LerOpcao()
    {
        ExibirOpcoes();
        return LeituraConsole.LerOpcao(_acoes.Count, true);
    }

    private static void ExibirOpcoes()
    {
        Console.WriteLine("\nOrdem Certa | Manutenção predial");
        Console.WriteLine("------------------------------------------------------------");
        Console.WriteLine("1. Cadastrar ordem de serviço");
        Console.WriteLine("2. Listar ordens de serviço");
        Console.WriteLine("3. Consultar previsão meteorológica");
        Console.WriteLine("4. Gerar planejamento");
        Console.WriteLine("5. Alterar estratégia de priorização");
        Console.WriteLine("0. Sair");
        Console.WriteLine();
    }

    private async Task ExecutarAcaoAsync(int opcao)
    {
        try
        {
            await _acoes[opcao]();
        }
        catch (FalhaIntegracaoException erro)
        {
            Console.WriteLine($"Integração indisponível: {erro.Message}");
        }
        catch (ArgumentException erro)
        {
            Console.WriteLine($"Não foi possível concluir a operação: {erro.Message}");
        }
    }
}
