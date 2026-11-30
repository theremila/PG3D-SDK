namespace Rilisoft;

internal sealed class LevelProgressMemento : IEquatable<LevelProgressMemento>
{
	[SerializeField]
	private string levelId; //Field offset: 0x10
	[SerializeField]
	private int coinCount; //Field offset: 0x18
	[SerializeField]
	private int gemCount; //Field offset: 0x1C
	[SerializeField]
	private int starCount; //Field offset: 0x20

	internal int CoinCount
	{
		internal get { } //Length: 4
		internal set { } //Length: 4
	}

	internal int GemCount
	{
		internal get { } //Length: 4
		internal set { } //Length: 4
	}

	internal string LevelId
	{
		internal get { } //Length: 66
		internal set { } //Length: 56
	}

	internal int StarCount
	{
		internal get { } //Length: 4
		internal set { } //Length: 4
	}

	public LevelProgressMemento(string 丛上三业丕不且专三) { }

	public override bool Equals(LevelProgressMemento 东丙丘丘万七且专丗) { }

	public virtual bool Equals(object 且丄丐丄丒丌东丙万) { }

	internal int get_CoinCount() { }

	internal int get_GemCount() { }

	internal string get_LevelId() { }

	internal int get_StarCount() { }

	public virtual int GetHashCode() { }

	internal void set_CoinCount(int 丞丟丟上七丗不下丐) { }

	internal void set_GemCount(int 丞丟丟上七丗不下丐) { }

	internal void set_LevelId(string 丞丟丟上七丗不下丐) { }

	internal void set_StarCount(int 丞丟丟上七丗不下丐) { }

	public virtual string ToString() { }

	internal static LevelProgressMemento 丟丅丅不丟丝世丑丗(LevelProgressMemento 万丟一专一下与下下, LevelProgressMemento 业万丑东不丗丆下七) { }

}
