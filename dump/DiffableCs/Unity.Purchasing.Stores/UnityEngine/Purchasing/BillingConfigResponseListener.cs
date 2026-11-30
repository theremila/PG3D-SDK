namespace UnityEngine.Purchasing;

internal class BillingConfigResponseListener : AndroidJavaProxy
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass4_0
	{
		public AndroidJavaObject billingResult; //Field offset: 0x10
		public AndroidJavaObject billingConfig; //Field offset: 0x18
		public BillingConfigResponseListener <>4__this; //Field offset: 0x20

		public <>c__DisplayClass4_0() { }

		internal void <onBillingConfigResponse>b__0() { }

	}

	private readonly Action<IGoogleBillingResult, String> m_OnResponse; //Field offset: 0x20
	private readonly IUtil m_Util; //Field offset: 0x28

	internal BillingConfigResponseListener(Action<IGoogleBillingResult, String> onResponse, IUtil util) { }

	[Preserve]
	public void onBillingConfigResponse(AndroidJavaObject billingResult, AndroidJavaObject billingConfig) { }

}
