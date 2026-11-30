namespace UnityEngine.Purchasing.CatalogListings;

[JsonConverter(typeof(JsonStringProductTypeConverter))]
[Preserve]
internal enum CatalogProductType : int
{
	Unknown = 0,
	Consumable = 1,
	NonConsumable = 2,
	Subscription = 3,
}
