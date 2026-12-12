namespace PGCompany.DataObjects;

[一七七丙丕丘丏东下(ConfigId::TemporaryWeapons (262), 丝丐东不丟丏丒与丟::NewtonSoftJson (1), True)]
internal sealed class 丝丛丈丁丘业东丟世
{
	[JsonConverter(typeof(丗丝丆丑且丒上丄丆))]
	public sealed class 丂七丕丑丏七丘丄丆
	{
		internal int 三下下丐丄七丏上下; //Field offset: 0x10
		internal int 丅丗万且与丁丂与丞; //Field offset: 0x14
		private string 三与丂丁下丂丅丁丅; //Field offset: 0x18

		internal string 丈丁丁丙丗业七不丑
		{
			internal get { } //Length: 116
			internal set { } //Length: 35
		}

		public 丂七丕丑丏七丘丄丆() { }

		internal static 丂七丕丑丏七丘丄丆 一丐丛一下丑丝下专(string 丁丅七专东上丗丁与) { }

		internal string 一丙丙上丅丅丅丈不() { }

		internal bool 丆丒且丛丐一且丛上() { }

		internal string 丐丐丏丒丌丘丁丅丗() { }

		internal void 业业丗丏丄专上丒不(string 丞丟丙丅下万丒丙七) { }

	}

	[CompilerGenerated]
	private sealed class 丄上世丙一丝丟丗东
	{
		public int weaponIndex; //Field offset: 0x10

		public 丄上世丙一丝丟丗东() { }

		internal bool 丘丞丌丝且七丆不丁(丐丞七丕丌丈丟专丗 candidate) { }

	}

	[CompilerGenerated]
	private sealed class 丆世丂丒东丙丙上丄
	{
		public int temporaryWeaponId; //Field offset: 0x10

		public 丆世丂丒东丙丙上丄() { }

		internal bool 丟丌下一丝丆不丄丟(丐丞七丕丌丈丟专丗 candidate) { }

	}

	public sealed class 与世丙丞下下丛丌丒
	{
		[JsonProperty("i")]
		internal int ItemIndex; //Field offset: 0x10
		[JsonProperty("c")]
		internal int Count; //Field offset: 0x14

		public 与世丙丞下下丛丌丒() { }

	}

	public sealed class 丐丞七丕丌丈丟专丗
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
		internal 丂七丕丑丏七丘丄丆 RenewPrice; //Field offset: 0x28
		[JsonProperty(PropertyName = "bp", NullValueHandling = NullValueHandling::Ignore (1))]
		internal 丂七丕丑丏七丘丄丆 BuyoutPrice; //Field offset: 0x30
		[JsonProperty(PropertyName = "op", NullValueHandling = NullValueHandling::Ignore (1))]
		internal 丂七丕丑丏七丘丄丆 OfferPrice; //Field offset: 0x38
		[JsonProperty(PropertyName = "alt", NullValueHandling = NullValueHandling::Ignore (1))]
		internal List<与世丙丞下下丛丌丒> AlternativeReward; //Field offset: 0x40

		public 丐丞七丕丌丈丟专丗() { }

		internal bool 一上丂万且与丘丑丄(int 丕下不万一万丘丅丒) { }

		internal bool 丄丄上丗丞丂丐丅丂(int 丕下不万一万丘丅丒) { }

		internal bool 丕万丁丗七一丝丕世() { }

	}

	public sealed class 丗丝丆丑且丒上丄丆 : JsonConverter
	{

		public 丗丝丆丑且丒上丄丆() { }

		public virtual bool CanConvert(Type 丆丐上丛丂丏丈东丅) { }

		public virtual object ReadJson(JsonReader 专下丂不丄世丗丑丒, Type 丆丐上丛丂丏丈东丅, object 丟专东丕丏上丏且丕, JsonSerializer 世丁丌丂丌丄丁丝丛) { }

		public virtual void WriteJson(JsonWriter 丒丏且丙丘丛丈丒丘, object 丞丟丙丅下万丒丙七, JsonSerializer 世丁丌丂丌丄丁丝丛) { }

	}

	internal const int 丕丕丈丆丈三七丏丘; //Field offset: 0x0
	[JsonProperty("tw")]
	internal List<丐丞七丕丌丈丟专丗> Weapons; //Field offset: 0x10
	[JsonProperty("ww")]
	internal int ExpiryWindowHours; //Field offset: 0x18
	[JsonProperty("ph")]
	internal int PushBeforeEndHours; //Field offset: 0x1C

	public 丝丛丈丁丘业东丟世() { }

	internal bool 丁不丟世丟丘且丗丛(int 与且三丕丞丂丈下一, out 丐丞七丕丌丈丟专丗 专不丏与丞专且丌丑) { }

	internal static bool 丏一三丆丈万上业丌(丝丛丈丁丘业东丟世 丌丑丛与不丙丟不与) { }

	internal bool 丕三与丌丆丙不业丁(int 不丒下丕丑七丈丘下, out 丐丞七丕丌丈丟专丗 专不丏与丞专且丌丑) { }

	private bool 丞丞丏不不万一丁丏(Predicate<丐丞七丕丌丈丟专丗> 丁丒一丟三丒下丛专, out 丐丞七丕丌丈丟专丗 专不丏与丞专且丌丑) { }

}
