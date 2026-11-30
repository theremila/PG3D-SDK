namespace UnityEngine.Purchasing.CatalogListings;

[Nullable(0)]
[NullableContext(1)]
[Preserve]
internal class JsonStringStoreConverter : JsonConverter<CatalogStore>
{

	public JsonStringStoreConverter() { }

	public virtual CatalogStore ReadJson(JsonReader reader, Type objectType, CatalogStore existingValue, bool hasExistingValue, JsonSerializer serializer) { }

	public virtual void WriteJson(JsonWriter writer, CatalogStore value, JsonSerializer serializer) { }

}
