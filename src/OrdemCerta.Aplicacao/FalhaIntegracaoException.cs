namespace OrdemCerta.Aplicacao;

public sealed class FalhaIntegracaoException : Exception
{
    public FalhaIntegracaoException(string mensagem) : base(mensagem)
    {
    }

    public FalhaIntegracaoException(string mensagem, Exception causa) : base(mensagem, causa)
    {
    }
}
