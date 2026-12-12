namespace PGCompany;

[JsonConverter(typeof(丟丈丝与丘丁丏业丌))]
internal class DecimalInterval : ICloneable
{
	public const string DELIMER; //Field offset: 0x0
	internal decimal From; //Field offset: 0x10
	internal decimal To; //Field offset: 0x20

	internal DecimalInterval() { }

	internal DecimalInterval(decimal 且丆丑不丄且丂东与, decimal 丌丆丆丘丞丁一丘且) { }

	public override object Clone() { }

	public virtual string ToString() { }

	internal static DecimalInterval 丌不七丈丞丐丈丞三(string 丁丅七专东上丗丁与) { }

	internal bool 不不一丛丝专东与丐(int 丟不丏丐三丈丏不业) { }

	internal bool 不不一丛丝专东与丐(decimal 丟不丏丐三丈丏不业) { }

	internal bool 不不一丛丝专东与丐(float 丟不丏丐三丈丏不业) { }

}
