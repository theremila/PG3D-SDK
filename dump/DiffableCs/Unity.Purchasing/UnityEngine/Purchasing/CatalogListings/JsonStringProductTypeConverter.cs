namespace UnityEngine.Purchasing.CatalogListings;

[Nullable(0)]
[NullableContext(1)]
[Preserve]
internal class JsonStringProductTypeConverter : JsonConverter<CatalogProductType>
{

	public JsonStringProductTypeConverter() { }

	public virtual CatalogProductType ReadJson(JsonReader reader, Type objectType, CatalogProductType existingValue, bool hasExistingValue, JsonSerializer serializer) { }

	public virtual void WriteJson(JsonWriter writer, CatalogProductType value, JsonSerializer serializer) { }

}
