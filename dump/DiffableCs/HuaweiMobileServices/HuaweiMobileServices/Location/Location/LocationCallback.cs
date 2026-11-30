namespace HuaweiMobileServices.Location.Location;

public class LocationCallback : JavaObjectWrapper
{
	private class LocationCallbackInterface : AndroidJavaProxy
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass2_0
		{
			public LocationCallbackInterface <>4__this; //Field offset: 0x10
			public LocationAvailability locationAvailability; //Field offset: 0x18

			public <>c__DisplayClass2_0() { }

			internal void <OnLocationAvailability>b__0() { }

		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass3_0
		{
			public LocationCallbackInterface <>4__this; //Field offset: 0x10
			public LocationResult locationResult; //Field offset: 0x18

			public <>c__DisplayClass3_0() { }

			internal void <OnLocationResult>b__0() { }

		}

		private readonly ILocationCallback mListener; //Field offset: 0x20

		public LocationCallbackInterface(ILocationCallback listener) { }

		public void OnLocationAvailability(LocationAvailability locationAvailability) { }

		public void OnLocationResult(LocationResult locationResult) { }

	}

	private static readonly AndroidJavaClass javaClass; //Field offset: 0x0

	private static LocationCallback() { }

	public LocationCallback(ILocationCallback listener) { }

	public LocationCallback(AndroidJavaObject javaObject) { }

}
