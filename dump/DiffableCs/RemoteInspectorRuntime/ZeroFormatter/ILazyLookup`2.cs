namespace ZeroFormatter;

internal interface ILazyLookup : ILookup<TKey, TElement>, IEnumerable<IGrouping`2<TKey, TElement>>, IEnumerable
{

}
