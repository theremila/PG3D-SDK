namespace UnityEngine.Purchasing.GoogleBilling.Models;

internal abstract class BillingClientBase : IBillingClientBase
{
	private static AndroidJavaClass s_BillingClientClass; //Field offset: 0x0
	[CompilerGenerated]
	private AndroidJavaObject <m_BillingClient>k__BackingField; //Field offset: 0x10
	protected string m_ObfuscatedAccountId; //Field offset: 0x18
	protected string m_ObfuscatedProfileId; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IUtil <m_Util>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly ITelemetryDiagnostics <m_TelemetryDiagnostics>k__BackingField; //Field offset: 0x30

	protected AndroidJavaObject m_BillingClient
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	protected ITelemetryDiagnostics m_TelemetryDiagnostics
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	protected IUtil m_Util
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	protected BillingClientBase(IUtil util, ITelemetryDiagnostics telemetryDiagnostics) { }

	[CompilerGenerated]
	protected AndroidJavaObject get_m_BillingClient() { }

	[CompilerGenerated]
	protected ITelemetryDiagnostics get_m_TelemetryDiagnostics() { }

	[CompilerGenerated]
	protected IUtil get_m_Util() { }

	internal static AndroidJavaClass GetBillingClientClass() { }

	[CompilerGenerated]
	protected void set_m_BillingClient(AndroidJavaObject value) { }

	public override void StartConnection(IBillingClientStateListener billingClientStateListener) { }

}
