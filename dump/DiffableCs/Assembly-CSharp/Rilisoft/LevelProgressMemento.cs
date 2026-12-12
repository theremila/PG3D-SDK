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

	public LevelProgressMemento(string 一丑上丄不业且丄万) { }

	public override bool Equals(LevelProgressMemento 丙丁不下下丅东丄三) { }

	public virtual bool Equals(object 丕世上丌丆丌丑丆且) { }

	internal int get_CoinCount() { }

	internal int get_GemCount() { }

	internal string get_LevelId() { }

	internal int get_StarCount() { }

	public virtual int GetHashCode() { }

	internal void set_CoinCount(int 丞丟丙丅下万丒丙七) { }

	internal void set_GemCount(int 丞丟丙丅下万丒丙七) { }

	internal void set_LevelId(string 丞丟丙丅下万丒丙七) { }

	internal void set_StarCount(int 丞丟丙丅下万丒丙七) { }

	public virtual string ToString() { }

	internal static LevelProgressMemento 下丆丂丘世世丗且丆(LevelProgressMemento 丅丄丆且丑丕七丂丞, LevelProgressMemento 七丅与东与丌与丌丒) { }

}
