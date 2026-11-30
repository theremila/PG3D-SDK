namespace Org.BouncyCastle.Crypto.Tls;

public abstract class EncryptionAlgorithm
{
	public const int NULL; //Field offset: 0x0
	[Obsolete]
	public const int AEAD_CHACHA20_POLY1305; //Field offset: 0x0
	public const int CHACHA20_POLY1305; //Field offset: 0x0
	public const int CAMELLIA_256_GCM; //Field offset: 0x0
	public const int CAMELLIA_128_GCM; //Field offset: 0x0
	public const int AES_256_CCM_8; //Field offset: 0x0
	public const int AES_256_CCM; //Field offset: 0x0
	public const int AES_128_CCM_8; //Field offset: 0x0
	public const int AES_128_CCM; //Field offset: 0x0
	public const int SEED_CBC; //Field offset: 0x0
	public const int CAMELLIA_256_CBC; //Field offset: 0x0
	public const int AES_128_OCB_TAGLEN96; //Field offset: 0x0
	public const int CAMELLIA_128_CBC; //Field offset: 0x0
	public const int AES_128_GCM; //Field offset: 0x0
	public const int AES_256_CBC; //Field offset: 0x0
	public const int AES_128_CBC; //Field offset: 0x0
	public const int cls_3DES_EDE_CBC; //Field offset: 0x0
	public const int DES_CBC; //Field offset: 0x0
	public const int DES40_CBC; //Field offset: 0x0
	public const int IDEA_CBC; //Field offset: 0x0
	public const int RC2_CBC_40; //Field offset: 0x0
	public const int RC4_128; //Field offset: 0x0
	public const int RC4_40; //Field offset: 0x0
	public const int AES_256_GCM; //Field offset: 0x0
	public const int AES_256_OCB_TAGLEN96; //Field offset: 0x0

	protected EncryptionAlgorithm() { }

}
