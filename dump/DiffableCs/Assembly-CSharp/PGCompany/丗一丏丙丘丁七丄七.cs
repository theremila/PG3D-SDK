namespace PGCompany;

[一七七丙丕丘丏东下(ConfigId::Promotions (91), 丝丐东不丟丏丒与丟::NewtonSoftJson (1), True)]
internal sealed class 丗一丏丙丘丁七丄七
{
	public class 下丄丁丂三丏丅上业
	{
		[JsonProperty("id")]
		internal 丑丑丗丂丝丗丕三专 Id; //Field offset: 0x10
		[JsonProperty("ds")]
		internal DateTime DateStart; //Field offset: 0x18
		[JsonProperty("de")]
		internal DateTime DateEnd; //Field offset: 0x20
		[JsonProperty("ti")]
		internal int TimerInterval; //Field offset: 0x28
		[JsonProperty("m")]
		internal 丑丑丗丂丝丗丕三专 Multiplier; //Field offset: 0x2C
		[JsonProperty("l")]
		internal 丑丑丗丂丝丗丕三专 Level; //Field offset: 0x34
		[JsonProperty("ml")]
		internal 丑丑丗丂丝丗丕三专 MaxLevel; //Field offset: 0x3C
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
		private bool 东丕丗专业丐东丘七; //Field offset: 0x68
		[JsonIgnore]
		private 丈万丕丆世丂丌业世<丅下丞七业丕丕丈不> 丕丛一业丞东丏丈丕; //Field offset: 0x70

		[JsonIgnore]
		internal 丈万丕丆世丂丌业世<丅下丞七业丕丕丈不> 丌业丕丆世不不丘丟
		{
			internal get { } //Length: 196
		}

		public 下丄丁丂三丏丅上业() { }

		internal 丈万丕丆世丂丌业世<丅下丞七业丕丕丈不> 丛丆丐与万七丐丞丙() { }

	}

	public sealed class 丏丅丅与上三七丝丄
	{
		[JsonProperty("psp")]
		internal int PaymentStatePeriod; //Field offset: 0x10
		[JsonProperty("ps")]
		internal Dictionary<Int32, IntInterval> _intPaymentStates; //Field offset: 0x18
		[JsonIgnore]
		private Dictionary<PlayerPaymentType, IntInterval> 万丐东丘且丁丗丙丌; //Field offset: 0x20

		[JsonIgnore]
		internal Dictionary<PlayerPaymentType, IntInterval> 一东丑丅丑三丆丒丞
		{
			internal get { } //Length: 444
			internal set { } //Length: 13
		}

		public 丏丅丅与上三七丝丄() { }

		internal void 不与丟万世万丙不丅(Dictionary<PlayerPaymentType, IntInterval> 丞丟丙丅下万丒丙七) { }

		internal Dictionary<PlayerPaymentType, IntInterval> 丏丌一丒一下三业不() { }

	}

	[JsonProperty("ps")]
	internal Dictionary<String, 丏丅丅与上三七丝丄> PromotionsSettings; //Field offset: 0x10
	[JsonProperty("cs")]
	internal List<下丄丁丂三丏丅上业> CurrencySales; //Field offset: 0x18
	[JsonProperty("pts")]
	internal List<丂下丘丕与三丟丟丅> PriceTierSettings; //Field offset: 0x20

	public 丗一丏丙丘丁七丄七() { }

	internal 丏丅丅与上三七丝丄 丄下丌丑丏丗丛三丐(string 丐丁丘丛丝七丘丛业) { }

}
