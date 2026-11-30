namespace Org.BouncyCastle.Crypto.Operators;

internal class VerifierCalculator : IStreamCalculator
{
	private readonly ISigner sig; //Field offset: 0x10
	private readonly Stream stream; //Field offset: 0x18

	public override Stream Stream
	{
		 get { } //Length: 5
	}

	internal VerifierCalculator(ISigner sig) { }

	public override Stream get_Stream() { }

	public override object GetResult() { }

}
