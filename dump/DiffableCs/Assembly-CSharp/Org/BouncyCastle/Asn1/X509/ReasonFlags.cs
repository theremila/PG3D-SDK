namespace Org.BouncyCastle.Asn1.X509;

public class ReasonFlags : DerBitString
{
	public const int Unused; //Field offset: 0x0
	public const int KeyCompromise; //Field offset: 0x0
	public const int CACompromise; //Field offset: 0x0
	public const int AffiliationChanged; //Field offset: 0x0
	public const int Superseded; //Field offset: 0x0
	public const int CessationOfOperation; //Field offset: 0x0
	public const int CertificateHold; //Field offset: 0x0
	public const int PrivilegeWithdrawn; //Field offset: 0x0
	public const int AACompromise; //Field offset: 0x0

	public ReasonFlags(int reasons) { }

	public ReasonFlags(DerBitString reasons) { }

}
