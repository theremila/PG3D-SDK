namespace PGCompany;

[丑丗丐丈下丂丑丕与(ConfigId::Promotions (91), 丑丕丏丕不丆丟丝下::NewtonSoftJson (1), True)]
internal sealed class 丗不且东丟专丁世丟
{
	public sealed class 一丟丏丞且丙丛丙七
	{
		[JsonProperty("psp")]
		internal int PaymentStatePeriod; //Field offset: 0x10
		[JsonProperty("ps")]
		internal Dictionary<Int32, IntInterval> _intPaymentStates; //Field offset: 0x18
		[JsonIgnore]
		private Dictionary<PlayerPaymentType, IntInterval> 七丆一丒七东与丆下; //Field offset: 0x20

		[JsonIgnore]
		internal Dictionary<PlayerPaymentType, IntInterval> 丅万丞丌上且一丙世
		{
			internal get { } //Length: 444
			internal set { } //Length: 13
		}

		public 一丟丏丞且丙丛丙七() { }

		internal void 丁丑七丆丞业丕与丕(Dictionary<PlayerPaymentType, IntInterval> 丞丟丟上七丗不下丐) { }

		internal Dictionary<PlayerPaymentType, IntInterval> 丈七丁丅丏丝七丄丂() { }

	}

	public class 丕丘丄丈东七丁丟且
	{
		[JsonProperty("id")]
		internal 丁丕三丟业丟七专不 Id; //Field offset: 0x10
		[JsonProperty("ds")]
		internal DateTime DateStart; //Field offset: 0x18
		[JsonProperty("de")]
		internal DateTime DateEnd; //Field offset: 0x20
		[JsonProperty("ti")]
		internal int TimerInterval; //Field offset: 0x28
		[JsonProperty("m")]
		internal 丁丕三丟业丟七专不 Multiplier; //Field offset: 0x2C
		[JsonProperty("l")]
		internal 丁丕三丟业丟七专不 Level; //Field offset: 0x34
		[JsonProperty("ml")]
		internal 丁丕三丟业丟七专不 MaxLevel; //Field offset: 0x3C
		[JsonProperty("ot")]
		internal bool OneTime; //Field offset: 0x44
		[JsonProperty("cr")]
		internal Dictionary<Int32, List`1<Int32>> CurrencyReals; //Field offset: 0x48
		[JsonProperty("c")]
		internal List<PlayerPaymentType> Cohorts; //Field offset: 0x50
		[JsonProperty("st")]
		internal bool ShowTimer; //Field offset: 0x58
		[JsonProperty("fp")]
		internal bool ForcePriority; //Field offset: 0x59
		[JsonProperty("ex")]
		internal string Expression; //Field offset: 0x60
		[JsonIgnore]
		private bool 丌丌一丟与丐且丑七; //Field offset: 0x68
		[JsonIgnore]
		private 丆丆七下丝丆丑七丒<丝万丞丅上东业且且> 不丑业东专下丛丘七; //Field offset: 0x70

		[JsonIgnore]
		internal 丆丆七下丝丆丑七丒<丝万丞丅上东业且且> 丙丄丁丞丗丘专丈丄
		{
			internal get { } //Length: 196
		}

		public 丕丘丄丈东七丁丟且() { }

		internal 丆丆七下丝丆丑七丒<丝万丞丅上东业且且> 丅丐三且丌七丗专丗() { }

	}

	[JsonProperty("ps")]
	internal Dictionary<String, 一丟丏丞且丙丛丙七> PromotionsSettings; //Field offset: 0x10
	[JsonProperty("cs")]
	internal List<丕丘丄丈东七丁丟且> CurrencySales; //Field offset: 0x18
	[JsonProperty("pts")]
	internal List<丝业丄丏丄丘丗丁下> PriceTierSettings; //Field offset: 0x20

	public 丗不且东丟专丁世丟() { }

	internal 一丟丏丞且丙丛丙七 丛丕三丑丛不一丁丟(string 丗丌不丆一三丌丑三) { }

}
