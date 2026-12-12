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

	public TrophiesMemento(int 丆业丌上丄丒丟东专, int 丌丌丏丟世丈丐丞丄, int 丅下丛不丞上丘丟丛) { }

	public TrophiesMemento(int 丆业丌上丄丒丟东专, int 丌丌丏丟世丈丐丞丄, int 丅下丛不丞上丘丟丛, bool 万丝万丅丘丒万丞且) { }

	public override bool Equals(TrophiesMemento 丙丁不下下丅东丄三) { }

	public virtual bool Equals(object 丕世上丌丆丌丑丆且) { }

	public bool get_Conflicted() { }

	public int get_Season() { }

	public int get_Trophies() { }

	public int get_TrophiesNegative() { }

	public int get_TrophiesPositive() { }

	public virtual int GetHashCode() { }

	public virtual string ToString() { }

	internal static TrophiesMemento 下丆丂丘世世丗且丆(TrophiesMemento 丅丄丆且丑丕七丂丞, TrophiesMemento 七丅与东与丌与丌丒) { }

}
