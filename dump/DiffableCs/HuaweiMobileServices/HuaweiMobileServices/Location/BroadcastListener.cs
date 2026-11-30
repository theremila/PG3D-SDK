namespace HuaweiMobileServices.Location;

public class BroadcastListener : JavaObjectWrapper
{
	private class BroadcastListenerInterfaceWrapper : AndroidJavaProxy
	{
		private readonly Action<AndroidIntent> m_Intent; //Field offset: 0x20

		public BroadcastListenerInterfaceWrapper(Action<AndroidIntent> intent) { }

		public void onReceive(AndroidJavaObject intent) { }

	}


	public BroadcastListener(Action<AndroidIntent> intent) { }

}
