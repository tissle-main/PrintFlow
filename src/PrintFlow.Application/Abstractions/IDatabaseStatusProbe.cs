namespace PrintFlow.Application.Abstractions;

public interface IDatabaseStatusProbe
{
    public abstract Task<DatabaseStatus> CheckAsync(CancellationToken cancellationToken);
}