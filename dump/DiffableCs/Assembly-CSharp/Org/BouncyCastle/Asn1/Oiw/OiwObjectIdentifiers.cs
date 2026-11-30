namespace Org.BouncyCastle.Asn1.Oiw;

public abstract class OiwObjectIdentifiers
{
	public static readonly DerObjectIdentifier MD4WithRsa; //Field offset: 0x0
	public static readonly DerObjectIdentifier MD5WithRsa; //Field offset: 0x8
	public static readonly DerObjectIdentifier MD4WithRsaEncryption; //Field offset: 0x10
	public static readonly DerObjectIdentifier DesEcb; //Field offset: 0x18
	public static readonly DerObjectIdentifier DesCbc; //Field offset: 0x20
	public static readonly DerObjectIdentifier DesOfb; //Field offset: 0x28
	public static readonly DerObjectIdentifier DesCfb; //Field offset: 0x30
	public static readonly DerObjectIdentifier DesEde; //Field offset: 0x38
	public static readonly DerObjectIdentifier IdSha1; //Field offset: 0x40
	public static readonly DerObjectIdentifier DsaWithSha1; //Field offset: 0x48
	public static readonly DerObjectIdentifier Sha1WithRsa; //Field offset: 0x50
	public static readonly DerObjectIdentifier ElGamalAlgorithm; //Field offset: 0x58

	private static OiwObjectIdentifiers() { }

	protected OiwObjectIdentifiers() { }

}
