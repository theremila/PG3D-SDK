namespace Photon.SocketServer.Security;

internal class DiffieHellmanCryptoProvider : ICryptoProvider, IDisposable
{
	private static readonly BigInteger primeRoot; //Field offset: 0x0
	private readonly BigInteger prime; //Field offset: 0x10
	private readonly BigInteger secret; //Field offset: 0x18
	private readonly BigInteger publicKey; //Field offset: 0x20
	private Rijndael crypto; //Field offset: 0x28
	private Byte[] sharedKey; //Field offset: 0x30

	public override Byte[] PublicKey
	{
		 get { } //Length: 29
	}

	private static DiffieHellmanCryptoProvider() { }

	public DiffieHellmanCryptoProvider() { }

	public DiffieHellmanCryptoProvider(Byte[] sharedSecretHash) { }

	private BigInteger CalculatePublicKey() { }

	private BigInteger CalculateSharedKey(BigInteger otherPartyPublicKey) { }

	public override Byte[] Decrypt(Byte[] data, int offset, int count) { }

	public override void DeriveSharedKey(Byte[] otherPartyPublicKey) { }

	public override void Dispose() { }

	protected void Dispose(bool disposing) { }

	public override Byte[] Encrypt(Byte[] data, int offset, int count) { }

	private BigInteger GenerateRandomSecret(int secretLength) { }

	public override Byte[] get_PublicKey() { }

}
