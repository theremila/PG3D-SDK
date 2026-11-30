namespace Org.BouncyCastle.Crypto.Operators;

internal class X509Utilities
{
	private static readonly Asn1Null derNull; //Field offset: 0x0
	private static readonly IDictionary algorithms; //Field offset: 0x8
	private static readonly IDictionary exParams; //Field offset: 0x10
	private static readonly ISet noParams; //Field offset: 0x18

	private static X509Utilities() { }

	public X509Utilities() { }

	private static RsassaPssParameters CreatePssParams(AlgorithmIdentifier hashAlgId, int saltSize) { }

	internal static IEnumerable GetAlgNames() { }

	internal static DerObjectIdentifier GetAlgorithmOid(string algorithmName) { }

	private static string GetDigestAlgName(DerObjectIdentifier digestAlgOID) { }

	internal static AlgorithmIdentifier GetSigAlgID(DerObjectIdentifier sigOid, string algorithmName) { }

	internal static string GetSignatureName(AlgorithmIdentifier sigAlgId) { }

}
