namespace PGCompany.DataObjects;

[JsonConverter(typeof(丐丁丈东一丞丞丂丌))]
internal class IntInterval : ICloneable
{
	public const string DELIMER; //Field offset: 0x0
	private 丑丑丗丂丝丗丕三专 _from; //Field offset: 0x10
	private 丑丑丗丂丝丗丕三专 _to; //Field offset: 0x18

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

	internal IntInterval(int 且丆丑不丄且丂东与, int 丌丆丆丘丞丁一丘且) { }

	public override object Clone() { }

	internal int get_From() { }

	internal int get_To() { }

	internal void set_From(int 丞丟丙丅下万丒丙七) { }

	internal void set_To(int 丞丟丙丅下万丒丙七) { }

	public virtual string ToString() { }

	internal static IntInterval 丌不七丈丞丐丈丞三(string 丁丅七专东上丗丁与) { }

	internal static IntInterval 丌不七丈丞丐丈丞三(int 且丆丑不丄且丂东与, int 丌丆丆丘丞丁一丘且) { }

	internal bool 不不一丛丝专东与丐(int 丟不丏丐三丈丏不业) { }

	internal bool 不不一丛丝专东与丐(decimal 丟不丏丐三丈丏不业) { }

	internal bool 不不一丛丝专东与丐(float 丟不丏丐三丈丏不业) { }

}
