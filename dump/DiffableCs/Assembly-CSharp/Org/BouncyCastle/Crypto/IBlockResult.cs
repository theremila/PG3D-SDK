namespace Org.BouncyCastle.Crypto;

public interface IBlockResult
{

	public Byte[] Collect() { }

	public int Collect(Byte[] destination, int offset) { }

}
