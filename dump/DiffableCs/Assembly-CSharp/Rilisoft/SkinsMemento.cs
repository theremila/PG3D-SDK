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

		internal string 丘专七丄专丙丐丟丅(SkinMemento s) { }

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

	public SkinsMemento(IEnumerable<SkinMemento> 东丕万丗丗东一丅上, IEnumerable<String> 下丗三与上丂三丁专, CapeMemento 丄丅丄丂丂业专万不) { }

	public SkinsMemento(IEnumerable<SkinMemento> 东丕万丗丗东一丅上, IEnumerable<String> 下丗三与上丂三丁专, CapeMemento 丄丅丄丂丂业专万不, bool 万丝万丅丘丒万丞且) { }

	public override bool Equals(SkinsMemento 丙丁不下下丅东丄三) { }

	public virtual bool Equals(object 丕世上丌丆丌丑丆且) { }

	public CapeMemento get_Cape() { }

	public bool get_Conflicted() { }

	public List<String> get_DeletedSkins() { }

	public List<SkinMemento> get_Skins() { }

	public virtual int GetHashCode() { }

	public virtual string ToString() { }

	internal static SkinsMemento 下丆丂丘世世丗且丆(SkinsMemento 丅丄丆且丑丕七丂丞, SkinsMemento 七丅与东与丌与丌丒) { }

	public Dictionary<String, SkinMemento> 丘丟丛下下丏专丟业() { }

}
