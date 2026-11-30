namespace UnityEngine.Purchasing.GoogleBilling.Models;

internal class ExternalBillingProgramClientInternal : BillingClientBase, IBillingClientBase
{
	internal static readonly BillingProgram[] k_CandidatePrograms; //Field offset: 0x0
	private BillingProgram m_BillingProgram; //Field offset: 0x38

	private static ExternalBillingProgramClientInternal() { }

	[Preserve]
	internal ExternalBillingProgramClientInternal(IUtil util, ITelemetryDiagnostics telemetryDiagnostics, BillingProgram billingProgram) { }

	[Preserve]
	internal ExternalBillingProgramClientInternal(IUtil util, ITelemetryDiagnostics telemetryDiagnostics) { }

}
