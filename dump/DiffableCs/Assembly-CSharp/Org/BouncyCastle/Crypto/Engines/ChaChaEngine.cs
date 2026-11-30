namespace Org.BouncyCastle.Crypto.Engines;

public class ChaChaEngine : Salsa20Engine
{

	public virtual string AlgorithmName
	{
		 get { } //Length: 71
	}

	public ChaChaEngine() { }

	public ChaChaEngine(int rounds) { }

	protected virtual void AdvanceCounter() { }

	internal static void ChachaCore(int rounds, UInt32[] input, UInt32[] x) { }

	protected virtual void GenerateKeyStream(Byte[] output) { }

	public virtual string get_AlgorithmName() { }

	protected virtual void ResetCounter() { }

	protected virtual void SetKey(Byte[] keyBytes, Byte[] ivBytes) { }

}
