namespace Xsolla.UserAccount;

internal class GetAttributesRequest
{
	public List<String> keys; //Field offset: 0x10
	public int publisher_project_id; //Field offset: 0x18
	public string user_id; //Field offset: 0x20

	public GetAttributesRequest(List<String> attributeKeys, string projectId, string userId) { }

}
