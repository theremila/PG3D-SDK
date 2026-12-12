namespace PGCompany.BM;

internal sealed class 专丞丘业不丏不丝万
{
	public enum 丂世丐丈万丒丛七三 : int
	{
		None = 0,
		RandomWeapon = 1,
		RandomGadget = 2,
		RandomPet = 3,
		RandomModule = 4,
	}

	public class 且丈丗丄丗专丈丟丘 : ICloneable
	{
		[JsonProperty("c")]
		internal decimal _chance; //Field offset: 0x10
		[JsonProperty("n")]
		internal int _count; //Field offset: 0x20

		[JsonIgnore]
		public decimal 丄丁丏世一丄丌丟丌
		{
			 get { } //Length: 11
			 set { } //Length: 8
		}

		[JsonIgnore]
		public int 上不丁与下丛丗三丕
		{
			 get { } //Length: 4
			 set { } //Length: 4
		}

		public 且丈丗丄丗专丈丟丘() { }

		public override object Clone() { }

		public void 丆丅下丂且丅丏丁丈(decimal 丞丟丙丅下万丒丙七) { }

		public int 专世上与专丐东丞且() { }

		public void 东丛丘丘丄丕丙丐下(int 丞丟丙丅下万丒丙七) { }

		public decimal 丝不丂丏丐丞一丘与() { }

	}

	[JsonProperty("i")]
	internal 丑丑丗丂丝丗丕三专 _itemIndex; //Field offset: 0x10
	[JsonProperty("r")]
	internal ItemRarity _rarity; //Field offset: 0x18
	[JsonProperty(PropertyName = "c", ItemConverterType = typeof(专丙丄丕丆万丕专丟))]
	internal List<东业丞丝一丝丑丈丞> _currencies; //Field offset: 0x20
	[JsonProperty("s")]
	internal 丝业下丒专丄下丏丏 _forSlotType; //Field offset: 0x28
	[JsonProperty("w")]
	internal 丑丑丗丂丝丗丕三专 weight; //Field offset: 0x2C
	[JsonProperty(PropertyName = "ot", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal 丂世丐丈万丒丛七三 _overrideType; //Field offset: 0x34
	[JsonProperty("rc")]
	internal Dictionary<Int32, 且丈丗丄丗专丈丟丘> _reals; //Field offset: 0x38

	[JsonIgnore]
	internal List<东业丞丝一丝丑丈丞> 丅丈业丝丌丗世丛丆
	{
		internal get { } //Length: 5
		internal set { } //Length: 13
	}

	[JsonIgnore]
	internal Dictionary<Int32, 且丈丗丄丗专丈丟丘> 丈丘上丁丂上丏东下
	{
		internal get { } //Length: 5
		internal set { } //Length: 13
	}

	[JsonIgnore]
	internal int 下万丆丒业丌丛丁丟
	{
		internal get { } //Length: 11
		internal set { } //Length: 30
	}

	[JsonIgnore]
	internal 上丕丂业丈丐七丆上 世丄丞万上丞丞丄丆
	{
		internal get { } //Length: 164
		internal set { } //Length: 41
	}

	[JsonIgnore]
	internal 丂世丐丈万丒丛七三 丘丙一七丑丗丏丌上
	{
		internal get { } //Length: 4
		internal set { } //Length: 4
	}

	[JsonIgnore]
	internal 丝业下丒专丄下丏丏 东丛万专上与下且丕
	{
		internal get { } //Length: 4
		internal set { } //Length: 4
	}

	[JsonIgnore]
	internal ItemRarity 丟一丒丝丈丅丟世三
	{
		internal get { } //Length: 4
		internal set { } //Length: 4
	}

	public 专丞丘业不丏不丝万() { }

	internal 丂世丐丈万丒丛七三 一丙丒丁上丛丏丅丕() { }

	internal 丝业下丒专丄下丏丏 丂与丅世万丗丆丌不() { }

	internal void 丄下东丙丁丒丙丘丌(int 丞丟丙丅下万丒丙七) { }

	internal void 丄丗丏世一丅丁世丑(ItemRarity 丞丟丙丅下万丒丙七) { }

	internal int 丅丌且丏业丛三丝丒() { }

	internal Dictionary<Int32, 且丈丗丄丗专丈丟丘> 万丄丈丗且世丏丁上() { }

	internal ItemRarity 丈丅一三三七丏与不() { }

	internal 上丕丂业丈丐七丆上 丌丁丌丒丈三丐三丒() { }

	internal void 不下万丟世上丏业丐(丂世丐丈万丒丛七三 丞丟丙丅下万丒丙七) { }

	internal void 丑丌丝万丝上且且丁(上丕丂业丈丐七丆上 丞丟丙丅下万丒丙七) { }

	internal List<东业丞丝一丝丑丈丞> 丗三不丁丐丗丐丂丒() { }

	internal void 且丆丆丐专专丘丝丕(List<东业丞丝一丝丑丈丞> 丞丟丙丅下万丒丙七) { }

	internal void 丛专丁丂丐与下丄上(丝业下丒专丄下丏丏 丞丟丙丅下万丒丙七) { }

	internal void 丝丕三与丐丝丕不丗(Dictionary<Int32, 且丈丗丄丗专丈丟丘> 丞丟丙丅下万丒丙七) { }

}
