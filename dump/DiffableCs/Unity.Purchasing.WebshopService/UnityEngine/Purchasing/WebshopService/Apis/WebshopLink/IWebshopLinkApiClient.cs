namespace UnityEngine.Purchasing.WebshopService.Apis.WebshopLink;

internal interface IWebshopLinkApiClient
{

	public Task<Response`1<WebshopLink>> CreateWebshopLinkAsync(CreateWebshopLinkRequest request, Configuration operationConfiguration = null) { }

}
