using System.Text;
using OrdemCerta.Aplicacao.Servicos;
using OrdemCerta.ConsoleApp;
using OrdemCerta.ConsoleApp.Interface;
using OrdemCerta.Dominio;
using OrdemCerta.Infraestrutura.OpenMeteo;
using OrdemCerta.Infraestrutura.Persistencia;

Console.InputEncoding = Encoding.UTF8;
Console.OutputEncoding = Encoding.UTF8;

using var httpClient = new HttpClient { Timeout = TimeSpan.FromSeconds(15) };
var cliente = new ClienteOpenMeteo(httpClient);
var localizacao = new LocalizacaoOpenMeteoAdapter(cliente);
var meteorologia = new MeteorologiaOpenMeteoAdapter(cliente);

if (args.Contains("--verificar-integracao"))
{
    return await new VerificacaoIntegracao(localizacao, meteorologia).ExecutarAsync();
}

var repositorio = new RepositorioOrdensEmMemoria();
var cadastro = new ServicoCadastro(repositorio);
DadosDemonstracao.Carregar(cadastro);

var selecao = new SelecaoLocalidade(localizacao);
var telaCadastro = new TelaCadastro(cadastro, selecao);
var telaListagem = new TelaListagem(repositorio);
var telaPrevisao = new TelaPrevisao(meteorologia, selecao);
var telaPlanejamento = new TelaPlanejamento(new ServicoPlanejamento(repositorio, meteorologia));
var menu = new MenuPrincipal(new Dictionary<int, Func<Task>>
{
    [1] = telaCadastro.ExibirAsync,
    [2] = telaListagem.ExibirAsync,
    [3] = telaPrevisao.ExibirAsync,
    [4] = telaPlanejamento.ExibirAsync,
    [5] = telaPlanejamento.AlterarEstrategiaAsync
});

Console.WriteLine("Ordens iniciais fictícias; dados mantidos somente em memória.");
Console.WriteLine("Previsões da Open-Meteo. Recomendações acadêmicas de chuva "
    + $"(limite de {AvaliadorChuva.LimiteProbabilidadeChuva}%).");
Console.WriteLine("O sistema não autoriza atividades perigosas nem substitui avaliações de segurança.");

try
{
    await menu.ExecutarAsync();
}
catch (EndOfStreamException)
{
    Console.WriteLine("\nEntrada encerrada. Os dados em memória serão descartados.");
}

return 0;
