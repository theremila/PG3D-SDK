namespace Org.BouncyCastle.Crypto.Agreement;

public class DHBasicAgreement : IBasicAgreement
{
	private DHPrivateKeyParameters key; //Field offset: 0x10
	private DHParameters dhParams; //Field offset: 0x18

	public DHBasicAgreement() { }

	public override BigInteger CalculateAgreement(ICipherParameters pubKey) { }

	public override int GetFieldSize() { }

	public override void Init(ICipherParameters parameters) { }

}
