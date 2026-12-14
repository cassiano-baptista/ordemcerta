using OrdemCerta.Dominio;

namespace OrdemCerta.Aplicacao.Contratos;

public interface IServicoMeteorologico
{
    Task<ResultadoPrevisao> ConsultarAsync(Localidade localidade, DateOnly data);
}
