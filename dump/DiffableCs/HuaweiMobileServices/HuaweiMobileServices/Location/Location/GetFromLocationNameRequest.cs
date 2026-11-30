namespace HuaweiMobileServices.Location.Location;

public class GetFromLocationNameRequest : JavaObjectWrapper
{
	private static readonly AndroidJavaClass javaClass; //Field offset: 0x0

	public string GetLocationName
	{
		 get { } //Length: 103
	}

	public double GetLowerLeftLatitude
	{
		 get { } //Length: 103
	}

	public double GetLowerLeftLongitude
	{
		 get { } //Length: 103
	}

	public int GetMaxResults
	{
		 get { } //Length: 103
	}

	public double GetUpperRightLatitude
	{
		 get { } //Length: 103
	}

	public double GetUpperRightLongitude
	{
		 get { } //Length: 103
	}

	private static GetFromLocationNameRequest() { }

	public GetFromLocationNameRequest(AndroidJavaObject javaObject) { }

	public GetFromLocationNameRequest(string locationName, int maxResult) { }

	public GetFromLocationNameRequest(string locationName, int maxResults, double lowerLeftLatitude, double lowerLeftLongitude, double upperRightLatitude, double upperRightLongitude) { }

	public string get_GetLocationName() { }

	public double get_GetLowerLeftLatitude() { }

	public double get_GetLowerLeftLongitude() { }

	public int get_GetMaxResults() { }

	public double get_GetUpperRightLatitude() { }

	public double get_GetUpperRightLongitude() { }

	public void SetLocationName(string locationName) { }

	public void SetLowerLeftLatitude(double lowerLeftLatitude) { }

	public void SetLowerLeftLongitude(double lowerLeftLongitude) { }

	public void SetMaxResults(int maxResults) { }

	public void SetUpperRightLatitude(double upperRightLatitude) { }

	public void SetUpperRightLongitude(double upperRightLongitude) { }

}
