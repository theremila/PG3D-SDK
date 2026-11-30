namespace Rilisoft;

internal struct CampaignProgressMemento : IEquatable<CampaignProgressMemento>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<LevelProgressMemento, String> <>9__10_0; //Field offset: 0x8
		public static Func<LevelProgressMemento, Boolean> <>9__11_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal bool 不丑一丞上丂丄东丐(LevelProgressMemento l) { }

		internal string 丏丂不万丆丆丌世丑(LevelProgressMemento l) { }

	}

	[SerializeField]
	private List<LevelProgressMemento> levels; //Field offset: 0x0
	private bool _conflicted; //Field offset: 0x8

	internal bool Conflicted
	{
		internal get { } //Length: 5
	}

	internal List<LevelProgressMemento> Levels
	{
		internal get { } //Length: 118
	}

	internal CampaignProgressMemento(bool 不七专丂丒东丘且丆) { }

	public override bool Equals(CampaignProgressMemento 东丙丘丘万七且专丗) { }

	public virtual bool Equals(object 且丄丐丄丒丌东丙万) { }

	internal bool get_Conflicted() { }

	internal List<LevelProgressMemento> get_Levels() { }

	public virtual int GetHashCode() { }

	public virtual string ToString() { }

	internal void 丌不上七丙下下与专() { }

	internal static CampaignProgressMemento 丟丅丅不丟丝世丑丗(CampaignProgressMemento 万丟一专一下与下下, CampaignProgressMemento 业万丑东不丗丆下七) { }

}
