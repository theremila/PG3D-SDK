namespace Org.BouncyCastle.Asn1.CryptoPro;

public sealed class ECGost3410NamedCurves
{
	internal static readonly IDictionary objIds; //Field offset: 0x0
	internal static readonly IDictionary parameters; //Field offset: 0x8
	internal static readonly IDictionary names; //Field offset: 0x10

	public static IEnumerable Names
	{
		 get { } //Length: 185
	}

	private static ECGost3410NamedCurves() { }

	private ECGost3410NamedCurves() { }

	public static IEnumerable get_Names() { }

	public static ECDomainParameters GetByName(string name) { }

	public static ECDomainParameters GetByOid(DerObjectIdentifier oid) { }

	public static string GetName(DerObjectIdentifier oid) { }

	public static DerObjectIdentifier GetOid(string name) { }

}
