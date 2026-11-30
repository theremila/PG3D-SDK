namespace Org.BouncyCastle.Crypto.Tls;

public abstract class TlsDHUtilities
{
	internal static readonly BigInteger Two; //Field offset: 0x0
	private static readonly string draft_ffdhe2432_p; //Field offset: 0x8
	internal static readonly DHParameters draft_ffdhe2432; //Field offset: 0x10
	private static readonly string draft_ffdhe3072_p; //Field offset: 0x18
	internal static readonly DHParameters draft_ffdhe3072; //Field offset: 0x20
	private static readonly string draft_ffdhe4096_p; //Field offset: 0x28
	internal static readonly DHParameters draft_ffdhe4096; //Field offset: 0x30
	private static readonly string draft_ffdhe6144_p; //Field offset: 0x38
	internal static readonly DHParameters draft_ffdhe6144; //Field offset: 0x40
	private static readonly string draft_ffdhe8192_p; //Field offset: 0x48
	internal static readonly DHParameters draft_ffdhe8192; //Field offset: 0x50

	private static TlsDHUtilities() { }

	protected TlsDHUtilities() { }

	public static void AddNegotiatedDheGroupsClientExtension(IDictionary extensions, Byte[] dheGroups) { }

	public static void AddNegotiatedDheGroupsServerExtension(IDictionary extensions, byte dheGroup) { }

	public static bool AreCompatibleParameters(DHParameters a, DHParameters b) { }

	public static Byte[] CalculateDHBasicAgreement(DHPublicKeyParameters publicKey, DHPrivateKeyParameters privateKey) { }

	public static bool ContainsDheCipherSuites(Int32[] cipherSuites) { }

	public static Byte[] CreateNegotiatedDheGroupsClientExtension(Byte[] dheGroups) { }

	public static Byte[] CreateNegotiatedDheGroupsServerExtension(byte dheGroup) { }

	private static BigInteger FromHex(string hex) { }

	private static DHParameters FromSafeP(string hexP) { }

	public static AsymmetricCipherKeyPair GenerateDHKeyPair(SecureRandom random, DHParameters dhParams) { }

	public static DHPrivateKeyParameters GenerateEphemeralClientKeyExchange(SecureRandom random, DHParameters dhParams, Stream output) { }

	public static DHPrivateKeyParameters GenerateEphemeralServerKeyExchange(SecureRandom random, DHParameters dhParams, Stream output) { }

	public static Byte[] GetNegotiatedDheGroupsClientExtension(IDictionary extensions) { }

	public static short GetNegotiatedDheGroupsServerExtension(IDictionary extensions) { }

	public static DHParameters GetParametersForDHEGroup(short dheGroup) { }

	public static bool IsDheCipherSuite(int cipherSuite) { }

	public static BigInteger ReadDHParameter(Stream input) { }

	public static Byte[] ReadNegotiatedDheGroupsClientExtension(Byte[] extensionData) { }

	public static byte ReadNegotiatedDheGroupsServerExtension(Byte[] extensionData) { }

	public static DHParameters ValidateDHParameters(DHParameters parameters) { }

	public static DHPublicKeyParameters ValidateDHPublicKey(DHPublicKeyParameters key) { }

	public static void WriteDHParameter(BigInteger x, Stream output) { }

}
