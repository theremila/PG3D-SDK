namespace CubicId.Sdk.SecureStorage;

public sealed class AesFacade
{
	private readonly SymmetricAlgorithm _aes; //Field offset: 0x10

	public AesFacade(Byte[] masterKey) { }

	public Byte[] Decrypt(Byte[] ciphertext) { }

	public Byte[] Encrypt(Byte[] plaintext, bool predictCapacity = false) { }

}
