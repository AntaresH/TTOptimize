using TTOptimize.Core.Statistics;


public abstract class StatisticsGroup<TKey> where TKey : IAggregationKey
{
    public string Id
    {
        get => Key.ToGroupId();
        set { } // LiteDB deszerializációhoz
    }

    public TKey Key { get; set; } = default!;
}