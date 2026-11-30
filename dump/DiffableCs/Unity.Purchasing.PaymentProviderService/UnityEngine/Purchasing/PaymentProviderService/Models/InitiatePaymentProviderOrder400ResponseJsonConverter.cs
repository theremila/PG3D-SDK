namespace UnityEngine.Purchasing.PaymentProviderService.Models;

[Preserve]
internal class InitiatePaymentProviderOrder400ResponseJsonConverter : JsonConverter
{

	public InitiatePaymentProviderOrder400ResponseJsonConverter() { }

	public virtual bool CanConvert(Type objectType) { }

	public virtual object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer) { }

	public virtual void WriteJson(JsonWriter writer, object value, JsonSerializer serializer) { }

}
