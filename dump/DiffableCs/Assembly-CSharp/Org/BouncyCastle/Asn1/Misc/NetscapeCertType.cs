namespace Org.BouncyCastle.Asn1.Misc;

public class NetscapeCertType : DerBitString
{
	public const int SslClient; //Field offset: 0x0
	public const int SslServer; //Field offset: 0x0
	public const int Smime; //Field offset: 0x0
	public const int ObjectSigning; //Field offset: 0x0
	public const int Reserved; //Field offset: 0x0
	public const int SslCA; //Field offset: 0x0
	public const int SmimeCA; //Field offset: 0x0
	public const int ObjectSigningCA; //Field offset: 0x0

	public NetscapeCertType(int usage) { }

	public NetscapeCertType(DerBitString usage) { }

	public virtual string ToString() { }

}
