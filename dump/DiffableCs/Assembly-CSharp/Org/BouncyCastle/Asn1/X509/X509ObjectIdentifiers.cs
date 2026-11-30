namespace Org.BouncyCastle.Asn1.X509;

public abstract class X509ObjectIdentifiers
{
	internal const string ID; //Field offset: 0x0
	public static readonly DerObjectIdentifier CommonName; //Field offset: 0x0
	public static readonly DerObjectIdentifier CountryName; //Field offset: 0x8
	public static readonly DerObjectIdentifier LocalityName; //Field offset: 0x10
	public static readonly DerObjectIdentifier StateOrProvinceName; //Field offset: 0x18
	public static readonly DerObjectIdentifier Organization; //Field offset: 0x20
	public static readonly DerObjectIdentifier OrganizationalUnitName; //Field offset: 0x28
	public static readonly DerObjectIdentifier id_at_telephoneNumber; //Field offset: 0x30
	public static readonly DerObjectIdentifier id_at_name; //Field offset: 0x38
	public static readonly DerObjectIdentifier IdSha1; //Field offset: 0x40
	public static readonly DerObjectIdentifier RipeMD160; //Field offset: 0x48
	public static readonly DerObjectIdentifier RipeMD160WithRsaEncryption; //Field offset: 0x50
	public static readonly DerObjectIdentifier IdEARsa; //Field offset: 0x58
	public static readonly DerObjectIdentifier IdPkix; //Field offset: 0x60
	public static readonly DerObjectIdentifier IdPE; //Field offset: 0x68
	public static readonly DerObjectIdentifier IdAD; //Field offset: 0x70
	public static readonly DerObjectIdentifier IdADCAIssuers; //Field offset: 0x78
	public static readonly DerObjectIdentifier IdADOcsp; //Field offset: 0x80
	public static readonly DerObjectIdentifier OcspAccessMethod; //Field offset: 0x88
	public static readonly DerObjectIdentifier CrlAccessMethod; //Field offset: 0x90

	private static X509ObjectIdentifiers() { }

	protected X509ObjectIdentifiers() { }

}
