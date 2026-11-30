namespace PGCompany.DataObjects;

[丑丗丐丈下丂丑丕与(ConfigId::TemporaryWeapons (262), 丑丕丏丕不丆丟丝下::NewtonSoftJson (1), True)]
internal sealed class 丗丒丕丗丒与万丘业
{
	[CompilerGenerated]
	private sealed class 七丛专业丗丝一三且
	{
		public int temporaryWeaponId; //Field offset: 0x10

		public 七丛专业丗丝一三且() { }

		internal bool 三丏丟丝丆丏丒丅东(丝丞专七不不万丏一 candidate) { }

	}

	public sealed class 丆上下一丙一丂丐丂 : JsonConverter
	{

		public 丆上下一丙一丂丐丂() { }

		public virtual bool CanConvert(Type 上丑上丟丏七丈丒丕) { }

		public virtual object ReadJson(JsonReader 丅丒丒丈上丂丈丁丅, Type 上丑上丟丏七丈丒丕, object 丒丅丆东丒世专三丄, JsonSerializer 一丝丘一丞且不丄世) { }

		public virtual void WriteJson(JsonWriter 下丗专世世丁丗东丞, object 丞丟丟上七丗不下丐, JsonSerializer 一丝丘一丞且不丄世) { }

	}

	[CompilerGenerated]
	private sealed class 万上丑丄且一且三丘
	{
		public int weaponIndex; //Field offset: 0x10

		public 万上丑丄且一且三丘() { }

		internal bool 业丟丒丕丅丘丏上上(丝丞专七不不万丏一 candidate) { }

	}

	public sealed class 世业丌丒一丆丅业丛
	{
		[JsonProperty("i")]
		internal int ItemIndex; //Field offset: 0x10
		[JsonProperty("c")]
		internal int Count; //Field offset: 0x14

		public 世业丌丒一丆丅业丛() { }

	}

	[JsonConverter(typeof(丆上下一丙一丂丐丂))]
	public sealed class 东一不丘丂丄丑丞丙
	{
		internal int 丕丒丘丈丟三丄丘不; //Field offset: 0x10
		internal int 丞业丄上七丈不丄丏; //Field offset: 0x14
		private string 下且丞不丘丟丒与丂; //Field offset: 0x18

		internal string 丒专丅丏业丙丆上丑
		{
			internal get { } //Length: 116
			internal set { } //Length: 35
		}

		public 东一不丘丂丄丑丞丙() { }

		internal bool 丂丗七一丆下丙丒且() { }

		internal string 七上专上专东丝丂丛() { }

		internal void 丄丟万专丙业丞上丐(string 丞丟丟上七丗不下丐) { }

		internal static 东一不丘丂丄丑丞丙 三业丕下丞丕业业丁(string 丛丁且不丏丑七丛丁) { }

		internal string 丑丗下丈七丙丙东下() { }

	}

	public sealed class 丝丞专七不不万丏一
	{
		[JsonProperty("id")]
		internal int Id; //Field offset: 0x10
		[JsonProperty("w")]
		internal int WeaponIndex; //Field offset: 0x14
		[JsonProperty("h")]
		internal int DurationHours; //Field offset: 0x18
		[JsonProperty(PropertyName = "rn", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal bool Renewable; //Field offset: 0x1C
		[JsonProperty(PropertyName = "rl", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal int RenewLimit; //Field offset: 0x20
		[JsonProperty(PropertyName = "rp", NullValueHandling = NullValueHandling::Ignore (1))]
		internal 东一不丘丂丄丑丞丙 RenewPrice; //Field offset: 0x28
		[JsonProperty(PropertyName = "bp", NullValueHandling = NullValueHandling::Ignore (1))]
		internal 东一不丘丂丄丑丞丙 BuyoutPrice; //Field offset: 0x30
		[JsonProperty(PropertyName = "op", NullValueHandling = NullValueHandling::Ignore (1))]
		internal 东一不丘丂丄丑丞丙 OfferPrice; //Field offset: 0x38
		[JsonProperty(PropertyName = "alt", NullValueHandling = NullValueHandling::Ignore (1))]
		internal List<世业丌丒一丆丅业丛> AlternativeReward; //Field offset: 0x40

		public 丝丞专七不不万丏一() { }

		internal bool 一丈丗且丐专丂一丈(int 上且丒且丈丟且世且) { }

		internal bool 一丑丐七丌业一丐丄(int 上且丒且丈丟且世且) { }

		internal bool 世一丄三专丐三丏丑() { }

	}

	internal const int 丏丅丂丅丏丞丁丐丈; //Field offset: 0x0
	[JsonProperty("tw")]
	internal List<丝丞专七不不万丏一> Weapons; //Field offset: 0x10
	[JsonProperty("ww")]
	internal int ExpiryWindowHours; //Field offset: 0x18
	[JsonProperty("ph")]
	internal int PushBeforeEndHours; //Field offset: 0x1C

	public 丗丒丕丗丒与万丘业() { }

	internal bool 一东丈丘丌丌东丙专(int 东业丒丌丐上东丝丅, out 丝丞专七不不万丏一 丟东丆丁东丌丛丑丌) { }

	internal static bool 七业业丄丁三丞丕三(丗丒丕丗丒与万丘业 丟丘丂丝丐万一丛丗) { }

	internal bool 丄业丅丄丙丑专丅丟(int 三丕丈丄丑不业丅丙, out 丝丞专七不不万丏一 丟东丆丁东丌丛丑丌) { }

	private bool 不东世三下万丕丘且(Predicate<丝丞专七不不万丏一> 丘丁丗世丐下丕丄一, out 丝丞专七不不万丏一 丟东丆丁东丌丛丑丌) { }

}
