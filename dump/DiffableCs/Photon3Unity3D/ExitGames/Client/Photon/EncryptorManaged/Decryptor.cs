namespace ExitGames.Client.Photon.EncryptorManaged;

public class Decryptor : CryptoBase
{
	private readonly Byte[] IV; //Field offset: 0x20
	private readonly Byte[] readBuffer; //Field offset: 0x28

	public Decryptor() { }

	public bool CheckHMAC(Byte[] data, int len) { }

	public Byte[] DecryptBufferWithIV(Byte[] data, int offset, int len, out int outLen) { }

}
