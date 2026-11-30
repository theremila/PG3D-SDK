namespace Org.BouncyCastle.Crypto.Engines;

public class ChaCha7539Engine : Salsa20Engine
{

	public virtual string AlgorithmName
	{
		 get { } //Length: 71
	}

	protected virtual int NonceSize
	{
		 get { } //Length: 6
	}

	public ChaCha7539Engine() { }

	protected virtual void AdvanceCounter() { }

	protected virtual void GenerateKeyStream(Byte[] output) { }

	public virtual string get_AlgorithmName() { }

	protected virtual int get_NonceSize() { }

	protected virtual void ResetCounter() { }

	protected virtual void SetKey(Byte[] keyBytes, Byte[] ivBytes) { }

}
