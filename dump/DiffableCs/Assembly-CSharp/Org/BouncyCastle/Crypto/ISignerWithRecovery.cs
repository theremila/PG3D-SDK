namespace Org.BouncyCastle.Crypto;

public interface ISignerWithRecovery : ISigner
{

	public Byte[] GetRecoveredMessage() { }

	public bool HasFullMessage() { }

	public void UpdateWithRecoveredMessage(Byte[] signature) { }

}
