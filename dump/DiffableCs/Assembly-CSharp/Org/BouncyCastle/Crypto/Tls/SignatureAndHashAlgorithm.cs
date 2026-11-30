namespace Org.BouncyCastle.Crypto.Tls;

public class SignatureAndHashAlgorithm
{
	protected readonly byte mHash; //Field offset: 0x10
	protected readonly byte mSignature; //Field offset: 0x11

	public override byte Hash
	{
		 get { } //Length: 5
	}

	public override byte Signature
	{
		 get { } //Length: 5
	}

	public SignatureAndHashAlgorithm(byte hash, byte signature) { }

	public override void Encode(Stream output) { }

	public virtual bool Equals(object obj) { }

	public override byte get_Hash() { }

	public override byte get_Signature() { }

	public virtual int GetHashCode() { }

	public static SignatureAndHashAlgorithm Parse(Stream input) { }

}
