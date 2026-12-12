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

	public SkinMemento(string 三丄丛丛丌丂三丂丏, string 丞七专万丞丐一三丒, string 世业丞丌丝丈丆丂丕) { }

	public override bool Equals(SkinMemento 丙丁不下下丅东丄三) { }

	public virtual bool Equals(object 丕世上丌丆丌丑丆且) { }

	public string get_Id() { }

	public string get_Name() { }

	public string get_Skin() { }

	public virtual int GetHashCode() { }

	public virtual string ToString() { }

	private int 丙丈丅丄丗丂丈世丘() { }

}
