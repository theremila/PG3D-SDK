namespace Org.BouncyCastle.Asn1.Nist;

public sealed class NistNamedCurves
{
	private static readonly IDictionary objIds; //Field offset: 0x0
	private static readonly IDictionary names; //Field offset: 0x8

	public static IEnumerable Names
	{
		 get { } //Length: 185
	}

	private static NistNamedCurves() { }

	private NistNamedCurves() { }

	private static void DefineCurveAlias(string name, DerObjectIdentifier oid) { }

	public static IEnumerable get_Names() { }

	public static X9ECParameters GetByName(string name) { }

	public static X9ECParameters GetByOid(DerObjectIdentifier oid) { }

	public static string GetName(DerObjectIdentifier oid) { }

	public static DerObjectIdentifier GetOid(string name) { }

}
