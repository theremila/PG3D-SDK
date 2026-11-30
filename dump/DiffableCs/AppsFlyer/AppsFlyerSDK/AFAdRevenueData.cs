namespace AppsFlyerSDK;

public class AFAdRevenueData
{
	[CompilerGenerated]
	private string <monetizationNetwork>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private MediationNetwork <mediationNetwork>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private string <currencyIso4217Code>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private double <eventRevenue>k__BackingField; //Field offset: 0x28

	public private string currencyIso4217Code
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private double eventRevenue
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private MediationNetwork mediationNetwork
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 5
	}

	public private string monetizationNetwork
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public AFAdRevenueData(string monetization, MediationNetwork mediation, string currency, double revenue) { }

	[CompilerGenerated]
	public string get_currencyIso4217Code() { }

	[CompilerGenerated]
	public double get_eventRevenue() { }

	[CompilerGenerated]
	public MediationNetwork get_mediationNetwork() { }

	[CompilerGenerated]
	public string get_monetizationNetwork() { }

	[CompilerGenerated]
	private void set_currencyIso4217Code(string value) { }

	[CompilerGenerated]
	private void set_eventRevenue(double value) { }

	[CompilerGenerated]
	private void set_mediationNetwork(MediationNetwork value) { }

	[CompilerGenerated]
	private void set_monetizationNetwork(string value) { }

}
