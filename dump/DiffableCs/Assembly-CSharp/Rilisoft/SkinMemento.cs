namespace Rilisoft;

public struct SkinMemento : IEquatable<SkinMemento>
{
	[SerializeField]
	private string id; //Field offset: 0x0
	[SerializeField]
	private string name; //Field offset: 0x8
	[SerializeField]
	private string skin; //Field offset: 0x10
	private Nullable<Int32> _skinHashCode; //Field offset: 0x18

	public string Id
	{
		 get { } //Length: 26
	}

	public string Name
	{
		 get { } //Length: 27
	}

	public string Skin
	{
		 get { } //Length: 27
	}

	public SkinMemento(string 丟丝万丏丟丑丈丗业, string 丐下丄丆丏世丁一一, string 丏专三丂上丞丕丒丕) { }

	public override bool Equals(SkinMemento 东丙丘丘万七且专丗) { }

	public virtual bool Equals(object 且丄丐丄丒丌东丙万) { }

	public string get_Id() { }

	public string get_Name() { }

	public string get_Skin() { }

	public virtual int GetHashCode() { }

	public virtual string ToString() { }

	private int 丙丝丘世丆丕丙七丑() { }

}
