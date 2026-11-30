namespace Org.BouncyCastle.Crypto.Operators;

internal class SigResult : IBlockResult
{
	private readonly ISigner sig; //Field offset: 0x10

	internal SigResult(ISigner sig) { }

	public override Byte[] Collect() { }

	public override int Collect(Byte[] destination, int offset) { }

}
