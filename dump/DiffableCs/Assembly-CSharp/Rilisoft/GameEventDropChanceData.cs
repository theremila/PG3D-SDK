namespace Rilisoft;

internal class GameEventDropChanceData
{
	public class 丁丛丁丄丕东丁丟丟
	{
		[JsonProperty("cid")]
		internal 丁丕三丟业丟七专不 _chestId; //Field offset: 0x10
		[JsonProperty("cd")]
		internal List<丆丂万且丑世丑万丘> ChanceDatas; //Field offset: 0x18

		[JsonIgnore]
		internal int 且丐与与东丄专丐丈
		{
			internal get { } //Length: 11
		}

		public 丁丛丁丄丕东丁丟丟() { }

		internal int 丘丘丞丏丞上丘丈丙() { }

	}

	public class 丆丂万且丑世丑万丘
	{
		[JsonConverter(typeof(东丝丛丞丄万丒丒下))]
		[JsonProperty("ct")]
		internal 万东丞丆丕丙且丞丟 Category; //Field offset: 0x10
		[JsonProperty("bc")]
		internal 丁丕三丟业丟七专不 _baseChance; //Field offset: 0x14
		[JsonProperty("mc")]
		internal 丁丕三丟业丟七专不 _maxChance; //Field offset: 0x1C
		[JsonProperty("su")]
		internal 丁丕三丟业丟七专不 _stepUp; //Field offset: 0x24
		[JsonProperty("sd")]
		internal 丁丕三丟业丟七专不 _stepDown; //Field offset: 0x2C
		[JsonProperty("pc")]
		internal 丁丕三丟业丟七专不 _paymentChance; //Field offset: 0x34

		[JsonIgnore]
		internal int 丁丄丘丌丐不丂且丗
		{
			internal get { } //Length: 11
		}

		[JsonIgnore]
		internal int 丁上与丛世丘丗七丙
		{
			internal get { } //Length: 11
		}

		[JsonIgnore]
		internal int 丈丒丈与丝丟丆丈丘
		{
			internal get { } //Length: 11
		}

		[JsonIgnore]
		internal int 与丏丙丞丘业世丄下
		{
			internal get { } //Length: 11
		}

		[JsonIgnore]
		internal int 丝丐东丞丁丅下丕万
		{
			internal get { } //Length: 11
		}

		public 丆丂万且丑世丑万丘() { }

		internal int 丁丘丌丘七丐丄丕丝() { }

		internal int 七专丞丕丁丐东丑丂() { }

		internal int 丒丁丏丂丟东丅丏丙() { }

		internal int 丕丗下业万专且丗丐() { }

		internal int 丟丏七丙丙丌丈丝万() { }

	}

	public class 下东丗万丐丙丈丄丒
	{
		[JsonProperty("ia")]
		internal 丁丕三丟业丟七专不 _inapp; //Field offset: 0x10
		[JsonProperty("ss")]
		internal 丁丕三丟业丟七专不 _superSpinCount; //Field offset: 0x18

		[JsonIgnore]
		internal int 丈丄一丟丅丟丘丁丈
		{
			internal get { } //Length: 11
		}

		[JsonIgnore]
		internal int 下丘丁世世丁丌世且
		{
			internal get { } //Length: 11
		}

		public 下东丗万丐丙丈丄丒() { }

		internal int 丆丕丆丈丙丁丐丅专() { }

		internal int 丒东丝丂下业丛一丏() { }

	}

	[JsonProperty("r")]
	internal 丁丕三丟业丟七专不 _roulettePrice; //Field offset: 0x10
	[JsonProperty("sc")]
	internal 丁丕三丟业丟七专不 _smallChestPrice; //Field offset: 0x18
	[JsonProperty("mc")]
	internal 丁丕三丟业丟七专不 _mediumChestPrice; //Field offset: 0x20
	[JsonProperty("bc")]
	internal 丁丕三丟业丟七专不 _bigChestPrice; //Field offset: 0x28
	[JsonProperty("suc")]
	internal 丁丕三丟业丟七专不 _superChestPrice; //Field offset: 0x30
	[JsonProperty("rp")]
	internal List<下东丗万丐丙丈丄丒> RoulettePaymentData; //Field offset: 0x38
	[JsonProperty("cp")]
	internal List<下东丗万丐丙丈丄丒> ChestPaymentData; //Field offset: 0x40
	[JsonProperty("rd")]
	internal List<丁丛丁丄丕东丁丟丟> RouletteDatas; //Field offset: 0x48
	[JsonProperty("cd")]
	internal List<丁丛丁丄丕东丁丟丟> ChestsDatas; //Field offset: 0x50

	[JsonIgnore]
	internal int BigChestPrice
	{
		internal get { } //Length: 11
	}

	[JsonIgnore]
	internal int MediumChestPrice
	{
		internal get { } //Length: 11
	}

	[JsonIgnore]
	internal int RoulettePrice
	{
		internal get { } //Length: 11
	}

	[JsonIgnore]
	internal int SmallChestPrice
	{
		internal get { } //Length: 11
	}

	[JsonIgnore]
	internal int SuperChestPrice
	{
		internal get { } //Length: 11
	}

	public GameEventDropChanceData() { }

	internal int get_BigChestPrice() { }

	internal int get_MediumChestPrice() { }

	internal int get_RoulettePrice() { }

	internal int get_SmallChestPrice() { }

	internal int get_SuperChestPrice() { }

}
