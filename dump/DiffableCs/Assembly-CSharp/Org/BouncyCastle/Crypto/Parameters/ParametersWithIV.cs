namespace Org.BouncyCastle.Crypto.Parameters;

public class ParametersWithIV : ICipherParameters
{
	private readonly ICipherParameters parameters; //Field offset: 0x10
	private readonly Byte[] iv; //Field offset: 0x18

	public ICipherParameters Parameters
	{
		 get { } //Length: 5
	}

	public ParametersWithIV(ICipherParameters parameters, Byte[] iv) { }

	public ParametersWithIV(ICipherParameters parameters, Byte[] iv, int ivOff, int ivLen) { }

	public ICipherParameters get_Parameters() { }

	public Byte[] GetIV() { }

}
