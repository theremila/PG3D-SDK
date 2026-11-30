namespace Org.BouncyCastle.Crypto;

public interface IStreamCalculator
{

	public Stream Stream
	{
		 get { } //Length: 0
	}

	public Stream get_Stream() { }

	public object GetResult() { }

}
