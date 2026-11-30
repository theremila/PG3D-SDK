namespace Org.BouncyCastle.Security;

public sealed class PublicKeyFactory
{

	private PublicKeyFactory() { }

	public static AsymmetricKeyParameter CreateKey(Byte[] keyInfoData) { }

	public static AsymmetricKeyParameter CreateKey(Stream inStr) { }

	public static AsymmetricKeyParameter CreateKey(SubjectPublicKeyInfo keyInfo) { }

	private static bool IsPkcsDHParam(Asn1Sequence seq) { }

	private static DHPublicKeyParameters ReadPkcsDHParam(DerObjectIdentifier algOid, BigInteger y, Asn1Sequence seq) { }

}
