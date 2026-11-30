namespace Org.BouncyCastle.Crypto.Agreement;

public class ECDHBasicAgreement : IBasicAgreement
{
	protected private ECPrivateKeyParameters privKey; //Field offset: 0x10

	public ECDHBasicAgreement() { }

	public override BigInteger CalculateAgreement(ICipherParameters pubKey) { }

	public override int GetFieldSize() { }

	public override void Init(ICipherParameters parameters) { }

}
