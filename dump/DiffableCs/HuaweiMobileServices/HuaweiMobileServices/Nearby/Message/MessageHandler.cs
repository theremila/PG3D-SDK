namespace HuaweiMobileServices.Nearby.Message;

public class MessageHandler : AndroidJavaProxy
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass2_0
	{
		public MessageHandler <>4__this; //Field offset: 0x10
		public AndroidJavaObject message; //Field offset: 0x18
		public AndroidJavaObject bleSignal; //Field offset: 0x20

		public <>c__DisplayClass2_0() { }

		internal void <onBleSignalChanged>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass3_0
	{
		public MessageHandler <>4__this; //Field offset: 0x10
		public AndroidJavaObject message; //Field offset: 0x18
		public AndroidJavaObject bleSignal; //Field offset: 0x20

		public <>c__DisplayClass3_0() { }

		internal void <onDistanceChanged>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass4_0
	{
		public MessageHandler <>4__this; //Field offset: 0x10
		public AndroidJavaObject message; //Field offset: 0x18

		public <>c__DisplayClass4_0() { }

		internal void <onFound>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass5_0
	{
		public MessageHandler <>4__this; //Field offset: 0x10
		public AndroidJavaObject message; //Field offset: 0x18

		public <>c__DisplayClass5_0() { }

		internal void <onLost>b__0() { }

	}

	private IMessageHandler IMessageHandler; //Field offset: 0x20

	public MessageHandler(IMessageHandler messageHandler) { }

	public void onBleSignalChanged(AndroidJavaObject message, AndroidJavaObject bleSignal) { }

	public void onDistanceChanged(AndroidJavaObject message, AndroidJavaObject bleSignal) { }

	public void onFound(AndroidJavaObject message) { }

	public void onLost(AndroidJavaObject message) { }

}
