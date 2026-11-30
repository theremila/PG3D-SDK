namespace HuaweiMobileServices.Location;

public class LocationCallbackListener : JavaObjectWrapper
{
	private class LocationCallbackListenerInterfaceWrapper : AndroidJavaProxy
	{
		private readonly Action<LocationResult> m_OnLocationResult; //Field offset: 0x20
		private readonly Action<LocationAvailability> m_OnLocationAvailability; //Field offset: 0x28

		public LocationCallbackListenerInterfaceWrapper(Action<LocationResult> onLocationResult, Action<LocationAvailability> onLocationAvailability) { }

		public void onLocationAvailability(AndroidJavaObject locationAvailability) { }

		public void onLocationResult(AndroidJavaObject locationResult) { }

	}


	public LocationCallbackListener(Action<LocationResult> onLocationResult, Action<LocationAvailability> onLocationAvailability) { }

}
