namespace UnityEngine.Purchasing.LiveContentAdapterService.Client;

[Preserve]
internal class ClientApiBaseRequest
{
	private static readonly Regex JsonRegex; //Field offset: 0x0

	private static ClientApiBaseRequest() { }

	public ClientApiBaseRequest() { }

	[Preserve]
	public List<String> AddParamsToQueryParams(List<String> queryParams, string key, string value) { }

	[Preserve]
	public List<String> AddParamsToQueryParams(List<String> queryParams, string key, List<String> values, string style, bool explode) { }

	[Preserve]
	public List<String> AddParamsToQueryParams(List<String> queryParams, Dictionary<String, String> modelVars) { }

	[Preserve]
	public List<String> AddParamsToQueryParams(List<String> queryParams, string key, T value) { }

	public string GenerateAcceptHeader(String[] accepts) { }

	public string GenerateContentTypeHeader(String[] contentTypes) { }

	[Preserve]
	public string GetPathParamString(List<String> pathParam) { }

}
