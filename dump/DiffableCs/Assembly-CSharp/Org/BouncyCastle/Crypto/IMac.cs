namespace Org.BouncyCastle.Crypto;

public interface IMac
{

	public string AlgorithmName
	{
		 get { } //Length: 0
	}

	public void BlockUpdate(Byte[] input, int inOff, int len) { }

	public int DoFinal(Byte[] output, int outOff) { }

	public string get_AlgorithmName() { }

	public int GetMacSize() { }

	public void Init(ICipherParameters parameters) { }

	public void Reset() { }

	public void Update(byte input) { }

}
