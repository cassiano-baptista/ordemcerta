using OrdemCerta.Aplicacao.Servicos;
using OrdemCerta.Dominio;
using OrdemCerta.Dominio.Fabricas;

namespace OrdemCerta.ConsoleApp;

internal static class DadosDemonstracao
{
    private static readonly Localidade _rioDeJaneiro =
        new("Rio de Janeiro / Rio de Janeiro", new Coordenadas(-22.90642, -43.18223));

    private static readonly Localidade _niteroi =
        new("Niterói / Rio de Janeiro", new Coordenadas(-22.88333, -43.10361));

    private static readonly Localidade _petropolis =
        new("Petrópolis / Rio de Janeiro", new Coordenadas(-22.505, -43.17861));

    private static readonly Localidade _saoPaulo =
        new("São Paulo / São Paulo", new Coordenadas(-23.5475, -46.63611));

    public static void Carregar(ServicoCadastro cadastro)
    {
        DateOnly amanha = DateOnly.FromDateTime(DateTime.Today).AddDays(1);
        var interna = new DadosOrdemServico
        {
            Descricao = "Revisão da iluminação de área interna",
            Localidade = _rioDeJaneiro,
            Prioridade = PrioridadeServico.Normal,
            Periodo = new PeriodoAtendimento(amanha, amanha)
        };
        cadastro.Cadastrar(interna, new OrdemInternaFactory());
        CarregarPinturaEInspecao(cadastro, interna);
        CarregarLimpezaEMuro(cadastro, interna);
    }

    private static void CarregarPinturaEInspecao(ServicoCadastro cadastro, DadosOrdemServico modelo)
    {
        var fabrica = new OrdemExternaFactory();
        cadastro.Cadastrar(modelo with
        {
            Descricao = "Pintura externa",
            Localidade = _niteroi,
            Prioridade = PrioridadeServico.Baixa,
            Periodo = new PeriodoAtendimento(modelo.Periodo.DataProgramada, modelo.Periodo.Prazo.AddDays(3))
        }, fabrica);
        cadastro.Cadastrar(modelo with
        {
            Descricao = "Inspeção de fachada",
            Localidade = _petropolis,
            Prioridade = PrioridadeServico.Alta,
            Periodo = new PeriodoAtendimento(modelo.Periodo.DataProgramada, modelo.Periodo.Prazo.AddDays(5))
        }, fabrica);
    }

    private static void CarregarLimpezaEMuro(ServicoCadastro cadastro, DadosOrdemServico modelo)
    {
        var fabrica = new OrdemExternaFactory();
        cadastro.Cadastrar(modelo with
        {
            Descricao = "Limpeza de pátio externo",
            Localidade = _saoPaulo,
            Periodo = new PeriodoAtendimento(modelo.Periodo.DataProgramada.AddDays(1), modelo.Periodo.Prazo.AddDays(1))
        }, fabrica);
        cadastro.Cadastrar(modelo with
        {
            Descricao = "Pintura de muro externo",
            Localidade = _petropolis,
            Periodo = new PeriodoAtendimento(modelo.Periodo.DataProgramada, modelo.Periodo.Prazo.AddDays(2))
        }, fabrica);
    }
}
