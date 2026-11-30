namespace Org.BouncyCastle.Crypto;

public interface IBasicAgreement
{

	public BigInteger CalculateAgreement(ICipherParameters pubKey) { }

	public int GetFieldSize() { }

	public void Init(ICipherParameters parameters) { }

}
