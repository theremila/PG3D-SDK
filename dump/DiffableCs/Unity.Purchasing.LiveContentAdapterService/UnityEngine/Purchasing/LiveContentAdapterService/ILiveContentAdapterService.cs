namespace UnityEngine.Purchasing.LiveContentAdapterService;

internal interface ILiveContentAdapterService
{

	public Task<List`1<ConfigContentData>> GetConfigsContent(string schema = null, string schemaVersion = null, Nullable<Int32> limit = null, string after = null) { }

}
