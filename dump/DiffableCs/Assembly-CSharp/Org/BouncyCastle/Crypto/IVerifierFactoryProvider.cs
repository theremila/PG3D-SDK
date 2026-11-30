namespace Org.BouncyCastle.Crypto;

public interface IVerifierFactoryProvider
{

	public IVerifierFactory CreateVerifierFactory(object algorithmDetails) { }

}
