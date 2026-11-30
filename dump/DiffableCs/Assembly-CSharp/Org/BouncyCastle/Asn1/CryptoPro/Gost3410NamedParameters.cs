namespace Org.BouncyCastle.Asn1.CryptoPro;

public sealed class Gost3410NamedParameters
{
	private static readonly IDictionary objIds; //Field offset: 0x0
	private static readonly IDictionary parameters; //Field offset: 0x8
	private static readonly Gost3410ParamSetParameters cryptoProA; //Field offset: 0x10
	private static readonly Gost3410ParamSetParameters cryptoProB; //Field offset: 0x18
	private static readonly Gost3410ParamSetParameters cryptoProXchA; //Field offset: 0x20

	public static IEnumerable Names
	{
		 get { } //Length: 184
	}

	private static Gost3410NamedParameters() { }

	private Gost3410NamedParameters() { }

	public static IEnumerable get_Names() { }

	public static Gost3410ParamSetParameters GetByName(string name) { }

	public static Gost3410ParamSetParameters GetByOid(DerObjectIdentifier oid) { }

	public static DerObjectIdentifier GetOid(string name) { }

}
