namespace Org.BouncyCastle.Security;

public sealed class SignerUtilities
{
	internal static readonly IDictionary algorithms; //Field offset: 0x0
	internal static readonly IDictionary oids; //Field offset: 0x8

	public static ICollection Algorithms
	{
		 get { } //Length: 117
	}

	private static SignerUtilities() { }

	private SignerUtilities() { }

	public static ICollection get_Algorithms() { }

	public static Asn1Encodable GetDefaultX509Parameters(DerObjectIdentifier id) { }

	public static Asn1Encodable GetDefaultX509Parameters(string algorithm) { }

	public static string GetEncodingName(DerObjectIdentifier oid) { }

	public static DerObjectIdentifier GetObjectIdentifier(string mechanism) { }

	private static Asn1Encodable GetPssX509Parameters(string digestName) { }

	public static ISigner GetSigner(DerObjectIdentifier id) { }

	public static ISigner GetSigner(string algorithm) { }

}
