namespace Org.BouncyCastle.Crypto.Operators;

internal class VerifierResult : IVerifier
{
	private readonly ISigner sig; //Field offset: 0x10

	internal VerifierResult(ISigner sig) { }

	public override bool IsVerified(Byte[] signature) { }

	public override bool IsVerified(Byte[] signature, int off, int length) { }

}
