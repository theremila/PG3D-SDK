//Type is in global namespace

public class AGSRequestPlayerResponse : AGSRequestResponse
{
	public AGSPlayer player; //Field offset: 0x20

	public AGSRequestPlayerResponse() { }

	public static AGSRequestPlayerResponse FromJSON(string json) { }

	public static AGSRequestPlayerResponse GetBlankResponseWithError(string error, int userData = 0) { }

	public static AGSRequestPlayerResponse GetPlatformNotSupportedResponse(int userData) { }

}
