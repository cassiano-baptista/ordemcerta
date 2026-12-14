using OrdemCerta.Aplicacao.Servicos;
using OrdemCerta.Dominio;
using OrdemCerta.Dominio.Fabricas;
using OrdemCerta.Dominio.Ordens;

namespace OrdemCerta.ConsoleApp.Interface;

internal sealed class TelaCadastro
{
    private readonly ServicoCadastro _cadastro;
    private readonly SelecaoLocalidade _selecaoLocalidade;

    public TelaCadastro(ServicoCadastro cadastro, SelecaoLocalidade selecaoLocalidade)
    {
        _cadastro = cadastro;
        _selecaoLocalidade = selecaoLocalidade;
    }

    public async Task ExibirAsync()
    {
        Console.WriteLine("\nCadastro de ordem de serviço");
        string descricao = LeituraConsole.LerTexto("Descrição: ");
        OrdemServicoFactory fabrica = SelecionarFabrica();
        PrioridadeServico prioridade = SelecionarPrioridade();
        Localidade? localidade = await _selecaoLocalidade.SelecionarAsync();

        if (localidade is null)
        {
            return;
        }

        var dados = new DadosOrdemServico
        {
            Descricao = descricao,
            Prioridade = prioridade,
            Localidade = localidade,
            Periodo = LerPeriodo()
        };
        OrdemServico ordem = _cadastro.Cadastrar(dados, fabrica);
        Console.WriteLine($"Ordem cadastrada: {ApresentacaoOrdens.Identificar(ordem)}");
    }

    private static OrdemServicoFactory SelecionarFabrica()
    {
        OrdemServicoFactory[] fabricas = [new OrdemInternaFactory(), new OrdemExternaFactory()];
        int escolha = LeituraConsole.Escolher("Tipo de serviço:", ["Interno", "Externo"]);
        return fabricas[escolha];
    }

    private static PrioridadeServico SelecionarPrioridade()
    {
        PrioridadeServico[] prioridades = Enum.GetValues<PrioridadeServico>();
        int escolha = LeituraConsole.Escolher("Prioridade:", prioridades.Select(valor => valor.ToString()).ToArray());
        return prioridades[escolha];
    }

    private static PeriodoAtendimento LerPeriodo()
    {
        DateOnly hoje = DateOnly.FromDateTime(DateTime.Today);
        DateOnly data = LeituraConsole.LerData("Data programada", hoje);
        DateOnly prazo = LeituraConsole.LerData("Prazo de atendimento", data);
        return new PeriodoAtendimento(data, prazo);
    }
}
