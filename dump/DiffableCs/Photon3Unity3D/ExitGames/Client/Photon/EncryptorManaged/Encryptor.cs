namespace ExitGames.Client.Photon.EncryptorManaged;

public class Encryptor : CryptoBase
{
	private static readonly Byte[] zeroBytes; //Field offset: 0x0

	private static Encryptor() { }

	public Encryptor() { }

	public void Encrypt(Byte[] data, int len, Byte[] output, ref int offset) { }

	public Byte[] FinishHMAC(Byte[] data, int offset, int count) { }

}
