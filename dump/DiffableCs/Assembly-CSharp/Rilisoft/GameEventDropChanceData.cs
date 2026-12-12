namespace Rilisoft;

internal class GameEventDropChanceData
{
	public class 上丏丛上丅丟丕丘下
	{
		[JsonProperty("ia")]
		internal 丑丑丗丂丝丗丕三专 _inapp; //Field offset: 0x10
		[JsonProperty("ss")]
		internal 丑丑丗丂丝丗丕三专 _superSpinCount; //Field offset: 0x18

		[JsonIgnore]
		internal int 下东一丘七丆一一丙
		{
			internal get { } //Length: 11
		}

		[JsonIgnore]
		internal int 丞丄丕丘丟且丛下丟
		{
			internal get { } //Length: 11
		}

		public 上丏丛上丅丟丕丘下() { }

		internal int 丁丕丄且丝丆丁丆业() { }

		internal int 丑丌三丑丌与丒丝丕() { }

	}

	public class 且丝丐丅丒七丆万不
	{
		[JsonProperty("cid")]
		internal 丑丑丗丂丝丗丕三专 _chestId; //Field offset: 0x10
		[JsonProperty("cd")]
		internal List<东丕下丏上丂丌丅丅> ChanceDatas; //Field offset: 0x18

		[JsonIgnore]
		internal int 丙一丈丕丛一且不丁
		{
			internal get { } //Length: 11
		}

		public 且丝丐丅丒七丆万不() { }

		internal int 万丗丌与东不丏丁丑() { }

	}

	public class 东丕下丏上丂丌丅丅
	{
		[JsonConverter(typeof(专丙丄丕丆万丕专丟))]
		[JsonProperty("ct")]
		internal 丙七丞七丈上丗世专 Category; //Field offset: 0x10
		[JsonProperty("bc")]
		internal 丑丑丗丂丝丗丕三专 _baseChance; //Field offset: 0x14
		[JsonProperty("mc")]
		internal 丑丑丗丂丝丗丕三专 _maxChance; //Field offset: 0x1C
		[JsonProperty("su")]
		internal 丑丑丗丂丝丗丕三专 _stepUp; //Field offset: 0x24
		[JsonProperty("sd")]
		internal 丑丑丗丂丝丗丕三专 _stepDown; //Field offset: 0x2C
		[JsonProperty("pc")]
		internal 丑丑丗丂丝丗丕三专 _paymentChance; //Field offset: 0x34

		[JsonIgnore]
		internal int 丈与丕丕丘丈上丛丆
		{
			internal get { } //Length: 11
		}

		[JsonIgnore]
		internal int 丕丐专丁丌万不丈东
		{
			internal get { } //Length: 11
		}

		[JsonIgnore]
		internal int 丘下丏丂丑丝丛丙丛
		{
			internal get { } //Length: 11
		}

		[JsonIgnore]
		internal int 丛丒世丌丑丗丂东丗
		{
			internal get { } //Length: 11
		}

		[JsonIgnore]
		internal int 东专丙丙丂丐丏丅丏
		{
			internal get { } //Length: 11
		}

		public 东丕下丏上丂丌丅丅() { }

		internal int 丁丒丝专万与丌专丞() { }

		internal int 三丑丛丕丝丛丛丄丘() { }

		internal int 下丟与丝丂一且丙丂() { }

		internal int 与丟丝万丘丞丂世丟() { }

		internal int 丙丌一东丞丙专丅丙() { }

	}

	[JsonProperty("r")]
	internal 丑丑丗丂丝丗丕三专 _roulettePrice; //Field offset: 0x10
	[JsonProperty("sc")]
	internal 丑丑丗丂丝丗丕三专 _smallChestPrice; //Field offset: 0x18
	[JsonProperty("mc")]
	internal 丑丑丗丂丝丗丕三专 _mediumChestPrice; //Field offset: 0x20
	[JsonProperty("bc")]
	internal 丑丑丗丂丝丗丕三专 _bigChestPrice; //Field offset: 0x28
	[JsonProperty("suc")]
	internal 丑丑丗丂丝丗丕三专 _superChestPrice; //Field offset: 0x30
	[JsonProperty("rp")]
	internal List<上丏丛上丅丟丕丘下> RoulettePaymentData; //Field offset: 0x38
	[JsonProperty("cp")]
	internal List<上丏丛上丅丟丕丘下> ChestPaymentData; //Field offset: 0x40
	[JsonProperty("rd")]
	internal List<且丝丐丅丒七丆万不> RouletteDatas; //Field offset: 0x48
	[JsonProperty("cd")]
	internal List<且丝丐丅丒七丆万不> ChestsDatas; //Field offset: 0x50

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
