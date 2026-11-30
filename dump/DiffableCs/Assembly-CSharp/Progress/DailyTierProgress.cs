namespace Progress;

internal class DailyTierProgress : ICloneable
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<DailyTierOffersSettingKey, String> <>9__11_0; //Field offset: 0x8
		public static Func<DailyTierOffersSettingKey, DailyTierOffersSettingKey> <>9__12_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal string 不丆丂与万东七丙七(DailyTierOffersSettingKey i) { }

		internal DailyTierOffersSettingKey 丏专丒丄丐七不与丒(DailyTierOffersSettingKey s) { }

	}

	public class DailyTierOffersSettingKey : IEquatable<DailyTierOffersSettingKey>
	{
		private const char SEPARATOR; //Field offset: 0x0
		[JsonProperty("c")]
		private 丁丕三丟业丟七专不 _costContainer; //Field offset: 0x10
		[JsonProperty("i")]
		private 丁丕三丟业丟七专不 _indexContainer; //Field offset: 0x18
		[CompilerGenerated]
		private string <Raw>k__BackingField; //Field offset: 0x20

		internal int Cost
		{
			internal get { } //Length: 11
			private set { } //Length: 30
		}

		internal int Index
		{
			internal get { } //Length: 11
			private set { } //Length: 30
		}

		[JsonProperty("r")]
		internal string Raw
		{
			[CompilerGenerated]
			internal get { } //Length: 5
			[CompilerGenerated]
			private set { } //Length: 13
		}

		[Obsolete("constructor only for serializator", True)]
		internal DailyTierOffersSettingKey() { }

		internal DailyTierOffersSettingKey(string 丛丁且不丏丑七丛丁) { }

		internal DailyTierOffersSettingKey(int 专丌七丏丟东丘丐丂, int 丏丛七专三丕丆世一) { }

		public override bool Equals(DailyTierOffersSettingKey 东丙丘丘万七且专丗) { }

		public virtual bool Equals(object 且丄丐丄丒丌东丙万) { }

		internal int get_Cost() { }

		internal int get_Index() { }

		[CompilerGenerated]
		internal string get_Raw() { }

		public virtual int GetHashCode() { }

		private void set_Cost(int 丞丟丟上七丗不下丐) { }

		private void set_Index(int 丞丟丟上七丗不下丐) { }

		[CompilerGenerated]
		private void set_Raw(string value) { }

		public virtual string ToString() { }

	}

	[JsonProperty("s")]
	private 丁丕三丟业丟七专不 _seasonIdContainer; //Field offset: 0x10
	[JsonProperty("i")]
	private 丁丕三丟业丟七专不 _generateIndexContainer; //Field offset: 0x18
	[JsonProperty("t")]
	internal string TierKey; //Field offset: 0x20
	[JsonProperty("ss")]
	internal List<DailyTierOffersSettingKey> SelectedSettings; //Field offset: 0x28

	internal int GenerateIndex
	{
		internal get { } //Length: 11
		internal set { } //Length: 30
	}

	internal int SeasonId
	{
		internal get { } //Length: 11
		internal set { } //Length: 30
	}

	public DailyTierProgress() { }

	public override object Clone() { }

	internal int get_GenerateIndex() { }

	internal int get_SeasonId() { }

	internal void set_GenerateIndex(int 丞丟丟上七丗不下丐) { }

	internal void set_SeasonId(int 丞丟丟上七丗不下丐) { }

	internal static Dictionary<String, Object> 一丆丅专一丛与世丌(DailyTierProgress 下与丟丞丕且丄丏不, DailyTierProgress 世万一丅丞丑丟丐丂) { }

	internal static Dictionary<String, Object> 丛丂且丛且与丏七丄(DailyTierProgress 万上与丗丏丒且丁丐) { }

}
