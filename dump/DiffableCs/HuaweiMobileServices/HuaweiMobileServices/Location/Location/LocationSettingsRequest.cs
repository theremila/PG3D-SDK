namespace HuaweiMobileServices.Location.Location;

public class LocationSettingsRequest : JavaObjectWrapper
{
	internal class Builder : JavaObjectWrapper
	{

		public Builder(AndroidJavaObject javaObject) { }

		public Builder() { }

		public Builder AddLocationRequest(LocationRequest request) { }

		public LocationSettingsRequest Build() { }

		public Builder SetAlwaysShow(bool show) { }

		public Builder SetNeedBle(bool needBle) { }

	}

	private static readonly AndroidJavaClass javaClass; //Field offset: 0x0

	private static LocationSettingsRequest() { }

	public LocationSettingsRequest(AndroidJavaObject javaObject) { }

}
