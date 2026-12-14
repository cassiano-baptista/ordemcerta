using OrdemCerta.Aplicacao.Contratos;
using OrdemCerta.Dominio;

namespace OrdemCerta.ConsoleApp.Interface;

internal sealed class SelecaoLocalidade
{
    private readonly IServicoLocalizacao _servicoLocalizacao;

    public SelecaoLocalidade(IServicoLocalizacao servicoLocalizacao)
    {
        _servicoLocalizacao = servicoLocalizacao;
    }

    public async Task<Localidade?> SelecionarAsync()
    {
        string cidade = LeituraConsole.LerTexto("Nome da cidade brasileira: ");
        IReadOnlyList<Localidade> localidades = await _servicoLocalizacao.PesquisarAsync(cidade);

        if (localidades.Count == 0)
        {
            Console.WriteLine("Cidade não encontrada. Tente pesquisar novamente pelo menu.");
            return null;
        }

        string[] opcoes = localidades.Select(Descrever).ToArray();
        int escolha = LeituraConsole.Escolher("Selecione a localidade:", opcoes);
        return localidades[escolha];
    }

    private static string Descrever(Localidade localidade)
    {
        return $"{localidade.Nome} ({localidade.Coordenadas.Latitude}; {localidade.Coordenadas.Longitude})";
    }
}
