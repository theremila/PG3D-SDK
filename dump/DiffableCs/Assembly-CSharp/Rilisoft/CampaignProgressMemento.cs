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

		internal bool 丁三七一七丏丝世丟(LevelProgressMemento l) { }

		internal string 业丘与丘丌万三且上(LevelProgressMemento l) { }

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

	internal CampaignProgressMemento(bool 万丝万丅丘丒万丞且) { }

	public override bool Equals(CampaignProgressMemento 丙丁不下下丅东丄三) { }

	public virtual bool Equals(object 丕世上丌丆丌丑丆且) { }

	internal bool get_Conflicted() { }

	internal List<LevelProgressMemento> get_Levels() { }

	public virtual int GetHashCode() { }

	public virtual string ToString() { }

	internal static CampaignProgressMemento 下丆丂丘世世丗且丆(CampaignProgressMemento 丅丄丆且丑丕七丂丞, CampaignProgressMemento 七丅与东与丌与丌丒) { }

	internal void 丕丐丙下上丁丝丐丑() { }

}
