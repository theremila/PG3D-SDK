namespace Rilisoft;

public struct SkinsMemento : IEquatable<SkinsMemento>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<SkinMemento, String> <>9__14_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal string 丐丗一丙世丛丙专丑(SkinMemento s) { }

	}

	private readonly bool _conflicted; //Field offset: 0x0
	[SerializeField]
	private CapeMemento cape; //Field offset: 0x8
	[SerializeField]
	private List<SkinMemento> skins; //Field offset: 0x20
	[SerializeField]
	private List<String> deletedSkins; //Field offset: 0x28

	public CapeMemento Cape
	{
		 get { } //Length: 21
	}

	public bool Conflicted
	{
		 get { } //Length: 4
	}

	public List<String> DeletedSkins
	{
		 get { } //Length: 122
	}

	public List<SkinMemento> Skins
	{
		 get { } //Length: 122
	}

	public SkinsMemento(IEnumerable<SkinMemento> 丛丆业丐业上东丙丁, IEnumerable<String> 东丗丅丅丏与丘丈专, CapeMemento 下且丄丗万丗丄丛丏) { }

	public SkinsMemento(IEnumerable<SkinMemento> 丛丆业丐业上东丙丁, IEnumerable<String> 东丗丅丅丏与丘丈专, CapeMemento 下且丄丗万丗丄丛丏, bool 不七专丂丒东丘且丆) { }

	public override bool Equals(SkinsMemento 东丙丘丘万七且专丗) { }

	public virtual bool Equals(object 且丄丐丄丒丌东丙万) { }

	public CapeMemento get_Cape() { }

	public bool get_Conflicted() { }

	public List<String> get_DeletedSkins() { }

	public List<SkinMemento> get_Skins() { }

	public virtual int GetHashCode() { }

	public virtual string ToString() { }

	public Dictionary<String, SkinMemento> 丆七下丏丏丝三丝丂() { }

	internal static SkinsMemento 丟丅丅不丟丝世丑丗(SkinsMemento 万丟一专一下与下下, SkinsMemento 业万丑东不丗丆下七) { }

}
