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

		internal DailyTierOffersSettingKey 上丞三专丟专丝一业(DailyTierOffersSettingKey s) { }

		internal string 不丏丂一丄丌东丈且(DailyTierOffersSettingKey i) { }

	}

	public class DailyTierOffersSettingKey : IEquatable<DailyTierOffersSettingKey>
	{
		private const char SEPARATOR; //Field offset: 0x0
		[JsonProperty("c")]
		private 丑丑丗丂丝丗丕三专 _costContainer; //Field offset: 0x10
		[JsonProperty("i")]
		private 丑丑丗丂丝丗丕三专 _indexContainer; //Field offset: 0x18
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

		internal DailyTierOffersSettingKey(string 丁丅七专东上丗丁与) { }

		internal DailyTierOffersSettingKey(int 万丘七丕丑丅丕丟东, int 东三丑丗丟丟丑丘与) { }

		public override bool Equals(DailyTierOffersSettingKey 丙丁不下下丅东丄三) { }

		public virtual bool Equals(object 丕世上丌丆丌丑丆且) { }

		internal int get_Cost() { }

		internal int get_Index() { }

		[CompilerGenerated]
		internal string get_Raw() { }

		public virtual int GetHashCode() { }

		private void set_Cost(int 丞丟丙丅下万丒丙七) { }

		private void set_Index(int 丞丟丙丅下万丒丙七) { }

		[CompilerGenerated]
		private void set_Raw(string value) { }

		public virtual string ToString() { }

	}

	[JsonProperty("s")]
	private 丑丑丗丂丝丗丕三专 _seasonIdContainer; //Field offset: 0x10
	[JsonProperty("i")]
	private 丑丑丗丂丝丗丕三专 _generateIndexContainer; //Field offset: 0x18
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

	internal void set_GenerateIndex(int 丞丟丙丅下万丒丙七) { }

	internal void set_SeasonId(int 丞丟丙丅下万丒丙七) { }

	internal static Dictionary<String, Object> 丕丕下丛万丏丛丆丕(DailyTierProgress 且上丈不丕丁丟丗一, DailyTierProgress 丕下丅丞业丝丐七丁) { }

	internal static Dictionary<String, Object> 丘丆丙丐丈七业不丏(DailyTierProgress 丘一丅丑丏丗丐万丞) { }

}
