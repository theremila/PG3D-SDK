namespace Org.BouncyCastle.Crypto.Parameters;

public class ParametersWithRandom : ICipherParameters
{
	private readonly ICipherParameters parameters; //Field offset: 0x10
	private readonly SecureRandom random; //Field offset: 0x18

	public ICipherParameters Parameters
	{
		 get { } //Length: 5
	}

	public SecureRandom Random
	{
		 get { } //Length: 5
	}

	public ParametersWithRandom(ICipherParameters parameters, SecureRandom random) { }

	public ParametersWithRandom(ICipherParameters parameters) { }

	public ICipherParameters get_Parameters() { }

	public SecureRandom get_Random() { }

	[Obsolete("Use Random property instead")]
	public SecureRandom GetRandom() { }

}
