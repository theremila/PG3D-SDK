namespace Org.BouncyCastle.Crypto.Tls;

public abstract class TlsEccUtilities
{
	private static readonly String[] CurveNames; //Field offset: 0x0

	private static TlsEccUtilities() { }

	protected TlsEccUtilities() { }

	public static void AddSupportedEllipticCurvesExtension(IDictionary extensions, Int32[] namedCurves) { }

	public static void AddSupportedPointFormatsExtension(IDictionary extensions, Byte[] ecPointFormats) { }

	public static bool AreOnSameCurve(ECDomainParameters a, ECDomainParameters b) { }

	public static Byte[] CalculateECDHBasicAgreement(ECPublicKeyParameters publicKey, ECPrivateKeyParameters privateKey) { }

	private static void CheckNamedCurve(Int32[] namedCurves, int namedCurve) { }

	public static bool ContainsEccCipherSuites(Int32[] cipherSuites) { }

	public static Byte[] CreateSupportedEllipticCurvesExtension(Int32[] namedCurves) { }

	public static Byte[] CreateSupportedPointFormatsExtension(Byte[] ecPointFormats) { }

	public static BigInteger DeserializeECFieldElement(int fieldSize, Byte[] encoding) { }

	public static ECPoint DeserializeECPoint(Byte[] ecPointFormats, ECCurve curve, Byte[] encoding) { }

	public static ECPublicKeyParameters DeserializeECPublicKey(Byte[] ecPointFormats, ECDomainParameters curve_params, Byte[] encoding) { }

	public static AsymmetricCipherKeyPair GenerateECKeyPair(SecureRandom random, ECDomainParameters ecParams) { }

	public static ECPrivateKeyParameters GenerateEphemeralClientKeyExchange(SecureRandom random, Byte[] ecPointFormats, ECDomainParameters ecParams, Stream output) { }

	internal static ECPrivateKeyParameters GenerateEphemeralServerKeyExchange(SecureRandom random, Int32[] namedCurves, Byte[] ecPointFormats, Stream output) { }

	public static string GetNameOfNamedCurve(int namedCurve) { }

	public static ECDomainParameters GetParametersForNamedCurve(int namedCurve) { }

	public static Int32[] GetSupportedEllipticCurvesExtension(IDictionary extensions) { }

	public static Byte[] GetSupportedPointFormatsExtension(IDictionary extensions) { }

	public static bool HasAnySupportedNamedCurves() { }

	public static bool IsCompressionPreferred(Byte[] ecPointFormats, byte compressionFormat) { }

	public static bool IsEccCipherSuite(int cipherSuite) { }

	public static bool IsSupportedNamedCurve(int namedCurve) { }

	public static int ReadECExponent(int fieldSize, Stream input) { }

	public static BigInteger ReadECFieldElement(int fieldSize, Stream input) { }

	public static BigInteger ReadECParameter(Stream input) { }

	public static ECDomainParameters ReadECParameters(Int32[] namedCurves, Byte[] ecPointFormats, Stream input) { }

	public static Int32[] ReadSupportedEllipticCurvesExtension(Byte[] extensionData) { }

	public static Byte[] ReadSupportedPointFormatsExtension(Byte[] extensionData) { }

	public static Byte[] SerializeECFieldElement(int fieldSize, BigInteger x) { }

	public static Byte[] SerializeECPoint(Byte[] ecPointFormats, ECPoint point) { }

	public static Byte[] SerializeECPublicKey(Byte[] ecPointFormats, ECPublicKeyParameters keyParameters) { }

	public static ECPublicKeyParameters ValidateECPublicKey(ECPublicKeyParameters key) { }

	public static void WriteECExponent(int k, Stream output) { }

	public static void WriteECFieldElement(ECFieldElement x, Stream output) { }

	public static void WriteECFieldElement(int fieldSize, BigInteger x, Stream output) { }

	public static void WriteECParameter(BigInteger x, Stream output) { }

	public static void WriteECPoint(Byte[] ecPointFormats, ECPoint point, Stream output) { }

	public static void WriteExplicitECParameters(Byte[] ecPointFormats, ECDomainParameters ecParameters, Stream output) { }

	public static void WriteNamedECParameters(int namedCurve, Stream output) { }

}
