namespace PrintFlow.UnitTests.Fakes;

internal sealed class FixedTimeProvider(DateTimeOffset thisNow) : TimeProvider
{
    #region Base
    public override DateTimeOffset GetUtcNow()
    {
        return thisNow;
    }
    #endregion
}