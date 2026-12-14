using System.Net;
using System.Text;

namespace OrdemCerta.Testes.Apoio;

internal sealed class HttpSimulado : HttpMessageHandler
{
    private readonly Func<HttpRequestMessage, HttpResponseMessage> _responder;

    public List<Uri> Enderecos { get; } = [];

    public HttpSimulado(string json)
    {
        _responder = _ => new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(json, Encoding.UTF8, "application/json")
        };
    }

    public HttpSimulado(Func<HttpRequestMessage, HttpResponseMessage> responder)
    {
        _responder = responder;
    }

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage requisicao,
        CancellationToken cancelamento)
    {
        Enderecos.Add(requisicao.RequestUri!);
        return Task.FromResult(_responder(requisicao));
    }
}
