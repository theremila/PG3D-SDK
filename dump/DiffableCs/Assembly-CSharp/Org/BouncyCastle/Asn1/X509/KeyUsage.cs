namespace Org.BouncyCastle.Asn1.X509;

public class KeyUsage : DerBitString
{
	public const int DigitalSignature; //Field offset: 0x0
	public const int NonRepudiation; //Field offset: 0x0
	public const int KeyEncipherment; //Field offset: 0x0
	public const int DataEncipherment; //Field offset: 0x0
	public const int KeyAgreement; //Field offset: 0x0
	public const int KeyCertSign; //Field offset: 0x0
	public const int CrlSign; //Field offset: 0x0
	public const int EncipherOnly; //Field offset: 0x0
	public const int DecipherOnly; //Field offset: 0x0

	public KeyUsage(int usage) { }

	private KeyUsage(DerBitString usage) { }

	public static KeyUsage GetInstance(object obj) { }

	public virtual string ToString() { }

}
