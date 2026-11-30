namespace HuaweiMobileServices.Location.Location;

public class GetFromLocationRequest : JavaObjectWrapper
{
	private static readonly AndroidJavaClass javaClass; //Field offset: 0x0

	public double GetLatitude
	{
		 get { } //Length: 103
	}

	public double GetLongitude
	{
		 get { } //Length: 103
	}

	public int GetMaxResults
	{
		 get { } //Length: 103
	}

	private static GetFromLocationRequest() { }

	public GetFromLocationRequest(AndroidJavaObject javaObject) { }

	public GetFromLocationRequest(double latitude, double longitude, int maxResults) { }

	public double get_GetLatitude() { }

	public double get_GetLongitude() { }

	public int get_GetMaxResults() { }

	public void SetLatitude(double latitude) { }

	public void SetLongitude(double longitude) { }

	public void SetMaxResults(int locationName) { }

}
