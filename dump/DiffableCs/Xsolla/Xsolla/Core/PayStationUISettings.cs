namespace Xsolla.Core;

public class PayStationUISettings
{
	internal enum PaystationSize : int
	{
		Auto = 0,
		Small = 1,
		Medium = 2,
		Large = 3,
	}

	internal enum PaystationVersion : int
	{
		Auto = 0,
		Desktop = 1,
		Mobile = 2,
	}

	public bool isFoldout; //Field offset: 0x10
	public string paystationThemeId; //Field offset: 0x18
	public PaystationSize paystationSize; //Field offset: 0x20
	public PaystationVersion paystationVersion; //Field offset: 0x24

	public PayStationUISettings() { }

	private string ConvertToString(PaystationSize size) { }

	private string ConvertToString(PaystationVersion version) { }

	private PayStationUI CreateSettings() { }

	public static PayStationUI GenerateSettings() { }

}
