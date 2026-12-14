using OrdemCerta.Dominio;
using OrdemCerta.Dominio.Fabricas;
using OrdemCerta.Dominio.Ordens;

namespace OrdemCerta.Testes.Apoio;

internal static class DadosTeste
{
    public static DateOnly Data => new(2030, 1, 10);

    public static DadosOrdemServico Dados => new()
    {
        Descricao = "Manutenção da fachada",
        Localidade = new Localidade("São Paulo / São Paulo", new Coordenadas(-23.5475, -46.63611)),
        Prioridade = PrioridadeServico.Normal,
        Periodo = new PeriodoAtendimento(Data, Data.AddDays(5))
    };

    public static OrdemServico CriarOrdem(PrioridadeServico prioridade, int diasPrazo)
    {
        return new OrdemExternaFactory().Criar(Dados with
        {
            Prioridade = prioridade,
            Periodo = new PeriodoAtendimento(Data, Data.AddDays(diasPrazo))
        });
    }

    public static ResultadoPrevisao Previsao(int probabilidadeChuva)
    {
        return ResultadoPrevisao.Disponivel(new PrevisaoMeteorologica(Data, probabilidadeChuva));
    }
}
