namespace CompraProgramada.Domain.Exceptions;

public class NotFoundException : Exception
{
    public string Codigo { get; }

    public NotFoundException(string message)
        : base(message)
    {
        Codigo = "NOT_FOUND";
    }

    public NotFoundException(string message, string codigo)
        : base(message)
    {
        Codigo = codigo;
    }

    public NotFoundException(string name, object key)
        : base($"Entidade \"{name}\" ({key}) não foi encontrada.")
    {
        Codigo = "NOT_FOUND";
    }
}