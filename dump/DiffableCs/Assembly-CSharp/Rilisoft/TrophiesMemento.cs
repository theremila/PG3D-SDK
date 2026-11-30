namespace Rilisoft;

public struct TrophiesMemento : IEquatable<TrophiesMemento>
{
	private readonly bool _conflicted; //Field offset: 0x0
	[SerializeField]
	private int trophiesNegative; //Field offset: 0x4
	[SerializeField]
	private int trophiesPositive; //Field offset: 0x8
	[SerializeField]
	private int season; //Field offset: 0xC

	public bool Conflicted
	{
		 get { } //Length: 4
	}

	public int Season
	{
		 get { } //Length: 4
	}

	public int Trophies
	{
		 get { } //Length: 7
	}

	public int TrophiesNegative
	{
		 get { } //Length: 4
	}

	public int TrophiesPositive
	{
		 get { } //Length: 4
	}

	public TrophiesMemento(int 丆丐丅世丘七世丝丅, int 万上三丙丟丗不丕下, int 且丏丌下丝丗三世丙) { }

	public TrophiesMemento(int 丆丐丅世丘七世丝丅, int 万上三丙丟丗不丕下, int 且丏丌下丝丗三世丙, bool 不七专丂丒东丘且丆) { }

	public override bool Equals(TrophiesMemento 东丙丘丘万七且专丗) { }

	public virtual bool Equals(object 且丄丐丄丒丌东丙万) { }

	public bool get_Conflicted() { }

	public int get_Season() { }

	public int get_Trophies() { }

	public int get_TrophiesNegative() { }

	public int get_TrophiesPositive() { }

	public virtual int GetHashCode() { }

	public virtual string ToString() { }

	internal static TrophiesMemento 丟丅丅不丟丝世丑丗(TrophiesMemento 万丟一专一下与下下, TrophiesMemento 业万丑东不丗丆下七) { }

}
