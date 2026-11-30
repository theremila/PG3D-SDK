namespace Xsolla.Core;

public class RedirectPolicySettings
{
	internal enum RedirectConditionsType : int
	{
		None = 0,
		Successful = 1,
		SuccessfulOrCanceled = 2,
		Any = 3,
	}

	internal enum StatusForManualRedirectionType : int
	{
		None = 0,
		Vc = 1,
		Successful = 2,
		SuccessfulOrCanceled = 3,
		Any = 4,
	}

	public bool IsFoldout; //Field offset: 0x10
	public bool UseSettingsFromPublisherAccount; //Field offset: 0x11
	public string ReturnUrl; //Field offset: 0x18
	public RedirectConditionsType RedirectConditions; //Field offset: 0x20
	public int Delay; //Field offset: 0x24
	public StatusForManualRedirectionType StatusForManualRedirection; //Field offset: 0x28
	public string RedirectButtonCaption; //Field offset: 0x30

	public RedirectPolicySettings() { }

	private string ConvertToString(RedirectConditionsType conditions) { }

	private string ConvertToString(StatusForManualRedirectionType status) { }

	private static RedirectPolicy CreateDefaultPaymentsPolicy() { }

	private RedirectPolicy CreatePolicy() { }

	public static RedirectPolicy GeneratePolicy() { }

}
