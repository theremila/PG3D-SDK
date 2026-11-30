//Type is in global namespace

public class AGSRequestBatchFriendsResponse : AGSRequestResponse
{
	public List<AGSPlayer> friends; //Field offset: 0x20

	public AGSRequestBatchFriendsResponse() { }

	public static AGSRequestBatchFriendsResponse FromJSON(string json) { }

	public static AGSRequestBatchFriendsResponse GetBlankResponseWithError(string error, List<String> friendIdsRequested = null, int userData = 0) { }

	public static AGSRequestBatchFriendsResponse GetPlatformNotSupportedResponse(List<String> friendIdsRequested, int userData) { }

}
