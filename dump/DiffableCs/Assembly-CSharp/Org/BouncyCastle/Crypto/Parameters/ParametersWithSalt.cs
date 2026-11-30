namespace Org.BouncyCastle.Crypto.Parameters;

public class ParametersWithSalt : ICipherParameters
{
	private Byte[] salt; //Field offset: 0x10
	private ICipherParameters parameters; //Field offset: 0x18

	public ICipherParameters Parameters
	{
		 get { } //Length: 5
	}

	public ParametersWithSalt(ICipherParameters parameters, Byte[] salt) { }

	public ParametersWithSalt(ICipherParameters parameters, Byte[] salt, int saltOff, int saltLen) { }

	public ICipherParameters get_Parameters() { }

	public Byte[] GetSalt() { }

}
