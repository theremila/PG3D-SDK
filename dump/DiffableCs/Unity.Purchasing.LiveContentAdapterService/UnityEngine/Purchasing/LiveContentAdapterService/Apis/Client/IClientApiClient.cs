namespace UnityEngine.Purchasing.LiveContentAdapterService.Apis.Client;

internal interface IClientApiClient
{

	public Task<Response`1<List`1<ClientFileWithContent>>> GetPlayerConfigsContentAsync(GetPlayerConfigsContentRequest request, Configuration operationConfiguration = null) { }

}
