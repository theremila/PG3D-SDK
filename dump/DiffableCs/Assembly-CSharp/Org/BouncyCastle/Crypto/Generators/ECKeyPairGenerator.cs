namespace Org.BouncyCastle.Crypto.Generators;

public class ECKeyPairGenerator : IAsymmetricCipherKeyPairGenerator
{
	private readonly string algorithm; //Field offset: 0x10
	private ECDomainParameters parameters; //Field offset: 0x18
	private DerObjectIdentifier publicKeyParamSet; //Field offset: 0x20
	private SecureRandom random; //Field offset: 0x28

	public ECKeyPairGenerator() { }

	public ECKeyPairGenerator(string algorithm) { }

	protected override ECMultiplier CreateBasePointMultiplier() { }

	internal static X9ECParameters FindECCurveByOid(DerObjectIdentifier oid) { }

	public override AsymmetricCipherKeyPair GenerateKeyPair() { }

	internal static ECPublicKeyParameters GetCorrespondingPublicKey(ECPrivateKeyParameters privKey) { }

	public override void Init(KeyGenerationParameters parameters) { }

}
