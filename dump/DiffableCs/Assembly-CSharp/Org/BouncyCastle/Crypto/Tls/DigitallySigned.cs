namespace Org.BouncyCastle.Crypto.Tls;

public class DigitallySigned
{
	protected readonly SignatureAndHashAlgorithm mAlgorithm; //Field offset: 0x10
	protected readonly Byte[] mSignature; //Field offset: 0x18

	public override SignatureAndHashAlgorithm Algorithm
	{
		 get { } //Length: 5
	}

	public override Byte[] Signature
	{
		 get { } //Length: 5
	}

	public DigitallySigned(SignatureAndHashAlgorithm algorithm, Byte[] signature) { }

	public override void Encode(Stream output) { }

	public override SignatureAndHashAlgorithm get_Algorithm() { }

	public override Byte[] get_Signature() { }

	public static DigitallySigned Parse(TlsContext context, Stream input) { }

}
