namespace Org.BouncyCastle.Crypto;

public interface IVerifier
{

	public bool IsVerified(Byte[] data) { }

	public bool IsVerified(Byte[] source, int off, int length) { }

}
