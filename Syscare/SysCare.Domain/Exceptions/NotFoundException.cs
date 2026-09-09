namespace SysCare.Domain.Exceptions;

public class NotFoundException : Exception
{
    public NotFoundException(string entityName, object id)
        : base($"Entidade '{entityName}' com identificador '{id}' não encontrada.") { }

    public NotFoundException(string message) : base(message) { }
}