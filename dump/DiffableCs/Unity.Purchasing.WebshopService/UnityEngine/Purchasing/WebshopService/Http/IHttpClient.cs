namespace UnityEngine.Purchasing.WebshopService.Http;

internal interface IHttpClient
{

	public Task<HttpClientResponse> MakeRequestAsync(string method, string url, Byte[] body, Dictionary<String, String> headers, int requestTimeout) { }

}
