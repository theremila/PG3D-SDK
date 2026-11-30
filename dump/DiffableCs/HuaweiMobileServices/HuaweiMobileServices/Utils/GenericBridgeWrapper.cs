namespace HuaweiMobileServices.Utils;

[Extension]
internal static class GenericBridgeWrapper
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass1_0
	{
		public Action<HMSException> onFailure; //Field offset: 0x10
		public JavaObjectWrapper javaObjectWrapper; //Field offset: 0x18
		public Action onSuccess; //Field offset: 0x20
		public Action <>9__3; //Field offset: 0x28
		public Action<AndroidIntent> <>9__2; //Field offset: 0x30

		public <>c__DisplayClass1_0() { }

		internal void <CallGenericBridge>b__0(AndroidJavaObject intent) { }

		internal void <CallGenericBridge>b__1(HMSException exception) { }

		internal void <CallGenericBridge>b__2(AndroidIntent nothing) { }

		internal void <CallGenericBridge>b__3() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass1_1
	{
		public HMSException exception; //Field offset: 0x10
		public <>c__DisplayClass1_0 CS$<>8__locals1; //Field offset: 0x18

		public <>c__DisplayClass1_1() { }

		internal void <CallGenericBridge>b__4() { }

	}

	private static readonly AndroidJavaClass sJavaClass; //Field offset: 0x0

	private static GenericBridgeWrapper() { }

	[Extension]
	public static void CallGenericBridge(JavaObjectWrapper javaObjectWrapper, string methodName, Action onSuccess, Action<HMSException> onFailure) { }

}
