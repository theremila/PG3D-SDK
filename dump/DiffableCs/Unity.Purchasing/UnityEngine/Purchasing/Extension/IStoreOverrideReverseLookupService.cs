namespace UnityEngine.Purchasing.Extension;

[NullableContext(2)]
internal interface IStoreOverrideReverseLookupService
{

	public Task<ResolvedUSku> ResolveAsync(string nativeId) { }

}
