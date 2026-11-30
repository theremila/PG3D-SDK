namespace PGCompany.DataObjects;

[JsonConverter(typeof(丘丆丟丏丞万丝丄丛))]
internal class IntInterval : ICloneable
{
	public const string DELIMER; //Field offset: 0x0
	private 丁丕三丟业丟七专不 _from; //Field offset: 0x10
	private 丁丕三丟业丟七专不 _to; //Field offset: 0x18

	internal int From
	{
		internal get { } //Length: 11
		internal set { } //Length: 30
	}

	internal int To
	{
		internal get { } //Length: 11
		internal set { } //Length: 30
	}

	[Obsolete("for serialization only")]
	internal IntInterval() { }

	internal IntInterval(int 七丆业专丒丌丌丏丄, int 丄丗丈万丆丅丅丏不) { }

	public override object Clone() { }

	internal int get_From() { }

	internal int get_To() { }

	internal void set_From(int 丞丟丟上七丗不下丐) { }

	internal void set_To(int 丞丟丟上七丗不下丐) { }

	public virtual string ToString() { }

	internal bool 丏丒丛不专丌丅丅丛(int 世丑业丄东丁世丙丕) { }

	internal bool 丏丒丛不专丌丅丅丛(decimal 世丑业丄东丁世丙丕) { }

	internal bool 丏丒丛不专丌丅丅丛(float 世丑业丄东丁世丙丕) { }

	internal static IntInterval 世丄丅丄七三不丅且(string 丛丁且不丏丑七丛丁) { }

	internal static IntInterval 世丄丅丄七三不丅且(int 七丆业专丒丌丌丏丄, int 丄丗丈万丆丅丅丏不) { }

}
