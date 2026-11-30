//Type is in global namespace

public class AGSRequestFriendIdsResponse : AGSRequestResponse
{
	public List<String> friendIds; //Field offset: 0x20

	public AGSRequestFriendIdsResponse() { }

	public static AGSRequestFriendIdsResponse FromJSON(string json) { }

	public static AGSRequestFriendIdsResponse GetBlankResponseWithError(string error, int userData = 0) { }

	public static AGSRequestFriendIdsResponse GetPlatformNotSupportedResponse(int userData) { }

}
