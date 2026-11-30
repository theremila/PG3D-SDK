namespace UnityEngine.Purchasing.Stores.Data.Insights.Models;

[Nullable(0)]
[NullableContext(1)]
internal sealed class PaymentOptionsShownEvent : IEventVariant
{
	[CompilerGenerated]
	private List<PaymentOption> <OptionsShown>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[Nullable(2)]
	private string <OptionsDefaultProvider>k__BackingField; //Field offset: 0x18

	[Nullable(2)]
	public string OptionsDefaultProvider
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 5
	}

	public List<PaymentOption> OptionsShown
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[CompilerGenerated]
	[NullableContext(2)]
	public string get_OptionsDefaultProvider() { }

	[CompilerGenerated]
	public List<PaymentOption> get_OptionsShown() { }

}
