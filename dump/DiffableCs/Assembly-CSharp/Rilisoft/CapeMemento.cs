namespace Rilisoft;

public struct CapeMemento : IEquatable<CapeMemento>
{
	[SerializeField]
	private long id; //Field offset: 0x0
	[SerializeField]
	private string cape; //Field offset: 0x8
	private Nullable<Int32> _capeHashCode; //Field offset: 0x10

	public string Cape
	{
		 get { } //Length: 27
	}

	public long Id
	{
		 get { } //Length: 4
	}

	public CapeMemento(long 丟丝万丏丟丑丈丗业, string 下且丄丗万丗丄丛丏) { }

	public override bool Equals(CapeMemento 东丙丘丘万七且专丗) { }

	public virtual bool Equals(object 且丄丐丄丒丌东丙万) { }

	public string get_Cape() { }

	public long get_Id() { }

	public virtual int GetHashCode() { }

	public virtual string ToString() { }

	internal static CapeMemento 丈七三三下下丑万专(CapeMemento 万丟一专一下与下下, CapeMemento 业万丑东不丗丆下七) { }

	private int 丕丑丐与与一丒上丅() { }

	internal static string 丛丛丅丛丘丂万专丟(string 业丘丘丈一丘丏丗上, string 丂丆丁丏且丑丑丕东) { }

}
