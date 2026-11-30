namespace Org.BouncyCastle.Asn1.X509;

public class CrlReason : DerEnumerated
{
	public const int Unspecified; //Field offset: 0x0
	public const int KeyCompromise; //Field offset: 0x0
	public const int CACompromise; //Field offset: 0x0
	public const int AffiliationChanged; //Field offset: 0x0
	public const int Superseded; //Field offset: 0x0
	public const int CessationOfOperation; //Field offset: 0x0
	public const int CertificateHold; //Field offset: 0x0
	public const int RemoveFromCrl; //Field offset: 0x0
	public const int PrivilegeWithdrawn; //Field offset: 0x0
	public const int AACompromise; //Field offset: 0x0
	private static readonly String[] ReasonString; //Field offset: 0x0

	private static CrlReason() { }

	public CrlReason(int reason) { }

	public CrlReason(DerEnumerated reason) { }

	public virtual string ToString() { }

}
