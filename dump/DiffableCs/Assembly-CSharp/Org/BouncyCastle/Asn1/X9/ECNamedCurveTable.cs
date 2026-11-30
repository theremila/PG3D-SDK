namespace Org.BouncyCastle.Asn1.X9;

public class ECNamedCurveTable
{

	public static IEnumerable Names
	{
		 get { } //Length: 511
	}

	public ECNamedCurveTable() { }

	public static IEnumerable get_Names() { }

	public static X9ECParameters GetByName(string name) { }

	public static X9ECParameters GetByOid(DerObjectIdentifier oid) { }

	public static string GetName(DerObjectIdentifier oid) { }

	public static DerObjectIdentifier GetOid(string name) { }

}
