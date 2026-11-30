namespace UnityEngine.Purchasing.Stores;

[NullableContext(1)]
internal interface IStoreOverrideLookupClient
{

	public Task<Dictionary`2<String, StoreOverrideMatch>> Lookup(string store) { }

}
