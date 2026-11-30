namespace Org.BouncyCastle.Crypto.Tls;

public abstract class TlsUtilities
{
	public static readonly Byte[] EmptyBytes; //Field offset: 0x0
	public static readonly Int16[] EmptyShorts; //Field offset: 0x8
	public static readonly Int32[] EmptyInts; //Field offset: 0x10
	public static readonly Int64[] EmptyLongs; //Field offset: 0x18
	internal static readonly Byte[] SSL_CLIENT; //Field offset: 0x20
	internal static readonly Byte[] SSL_SERVER; //Field offset: 0x28
	internal static readonly Byte[][] SSL3_CONST; //Field offset: 0x30

	private static TlsUtilities() { }

	protected TlsUtilities() { }

	public static void AddSignatureAlgorithmsExtension(IDictionary extensions, IList supportedSignatureAlgorithms) { }

	internal static Byte[] CalculateKeyBlock(TlsContext context, int size) { }

	internal static Byte[] CalculateKeyBlock_Ssl(Byte[] master_secret, Byte[] random, int size) { }

	internal static Byte[] CalculateMasterSecret(TlsContext context, Byte[] pre_master_secret) { }

	internal static Byte[] CalculateMasterSecret_Ssl(Byte[] pre_master_secret, Byte[] random) { }

	internal static Byte[] CalculateVerifyData(TlsContext context, string asciiLabel, Byte[] handshakeHash) { }

	public static void CheckUint16(int i) { }

	public static void CheckUint16(long i) { }

	public static void CheckUint24(int i) { }

	public static void CheckUint24(long i) { }

	public static void CheckUint32(long i) { }

	public static void CheckUint48(long i) { }

	public static void CheckUint64(long i) { }

	public static void CheckUint8(int i) { }

	public static void CheckUint8(long i) { }

	public static IDigest CloneHash(byte hashAlgorithm, IDigest hash) { }

	public static IDigest ClonePrfHash(int prfAlgorithm, IDigest hash) { }

	internal static Byte[] Concat(Byte[] a, Byte[] b) { }

	public static IDigest CreateHash(byte hashAlgorithm) { }

	public static IDigest CreateHash(SignatureAndHashAlgorithm signatureAndHashAlgorithm) { }

	public static IDigest CreatePrfHash(int prfAlgorithm) { }

	public static Byte[] CreateSignatureAlgorithmsExtension(IList supportedSignatureAlgorithms) { }

	public static TlsSigner CreateTlsSigner(byte clientCertificateType) { }

	public static Byte[] EncodeOpaque8(Byte[] buf) { }

	public static void EncodeSupportedSignatureAlgorithms(IList supportedSignatureAlgorithms, bool allowAnonymous, Stream output) { }

	public static Byte[] EncodeUint16ArrayWithUint16Length(Int32[] uints) { }

	public static Byte[] EncodeUint8ArrayWithUint8Length(Byte[] uints) { }

	private static Byte[][] GenSsl3Const() { }

	public static int GetCipherType(int ciphersuite) { }

	internal static short GetClientCertificateType(Certificate clientCertificate, Certificate serverCertificate) { }

	public static IList GetDefaultDssSignatureAlgorithms() { }

	public static IList GetDefaultECDsaSignatureAlgorithms() { }

	public static IList GetDefaultRsaSignatureAlgorithms() { }

	public static IList GetDefaultSupportedSignatureAlgorithms() { }

	public static int GetEncryptionAlgorithm(int ciphersuite) { }

	public static Byte[] GetExtensionData(IDictionary extensions, int extensionType) { }

	public static byte GetHashAlgorithmForPrfAlgorithm(int prfAlgorithm) { }

	public static int GetKeyExchangeAlgorithm(int ciphersuite) { }

	public static int GetMacAlgorithm(int ciphersuite) { }

	public static ProtocolVersion GetMinimumVersion(int ciphersuite) { }

	public static DerObjectIdentifier GetOidForHashAlgorithm(byte hashAlgorithm) { }

	public static IList GetSignatureAlgorithmsExtension(IDictionary extensions) { }

	public static SignatureAndHashAlgorithm GetSignatureAndHashAlgorithm(TlsContext context, TlsSignerCredentials signerCredentials) { }

	public static bool HasExpectedEmptyExtensionData(IDictionary extensions, int extensionType, byte alertDescription) { }

	public static bool HasSigningCapability(byte clientCertificateType) { }

	internal static void HMacHash(IDigest digest, Byte[] secret, Byte[] seed, Byte[] output) { }

	public static TlsSession ImportSession(Byte[] sessionID, SessionParameters sessionParameters) { }

	public static bool IsAeadCipherSuite(int ciphersuite) { }

	public static bool IsBlockCipherSuite(int ciphersuite) { }

	public static bool IsSignatureAlgorithmsExtensionAllowed(ProtocolVersion clientVersion) { }

	public static bool IsSsl(TlsContext context) { }

	public static bool IsStreamCipherSuite(int ciphersuite) { }

	public static bool IsTlsV11(TlsContext context) { }

	public static bool IsTlsV11(ProtocolVersion version) { }

	public static bool IsTlsV12(ProtocolVersion version) { }

	public static bool IsTlsV12(TlsContext context) { }

	public static bool IsValidCipherSuiteForVersion(int cipherSuite, ProtocolVersion serverVersion) { }

	public static bool IsValidUint16(long i) { }

	public static bool IsValidUint16(int i) { }

	public static bool IsValidUint24(int i) { }

	public static bool IsValidUint24(long i) { }

	public static bool IsValidUint32(long i) { }

	public static bool IsValidUint48(long i) { }

	public static bool IsValidUint64(long i) { }

	public static bool IsValidUint8(long i) { }

	public static bool IsValidUint8(int i) { }

	public static IList ParseSupportedSignatureAlgorithms(bool allowAnonymous, Stream input) { }

	public static Byte[] PRF(TlsContext context, Byte[] secret, string asciiLabel, Byte[] seed, int size) { }

	public static Byte[] PRF_legacy(Byte[] secret, string asciiLabel, Byte[] seed, int size) { }

	internal static Byte[] PRF_legacy(Byte[] secret, Byte[] label, Byte[] labelSeed, int size) { }

	public static Byte[] ReadAllOrNothing(int length, Stream input) { }

	public static Asn1Object ReadAsn1Object(Byte[] encoding) { }

	public static Asn1Object ReadDerObject(Byte[] encoding) { }

	public static void ReadFully(Byte[] buf, Stream input) { }

	public static Byte[] ReadFully(int length, Stream input) { }

	public static Byte[] ReadOpaque16(Stream input) { }

	public static Byte[] ReadOpaque24(Stream input) { }

	public static Byte[] ReadOpaque8(Stream input) { }

	public static IList ReadSignatureAlgorithmsExtension(Byte[] extensionData) { }

	public static int ReadUint16(Stream input) { }

	public static int ReadUint16(Byte[] buf, int offset) { }

	public static Int32[] ReadUint16Array(int count, Stream input) { }

	public static int ReadUint24(Stream input) { }

	public static int ReadUint24(Byte[] buf, int offset) { }

	public static long ReadUint32(Stream input) { }

	public static long ReadUint32(Byte[] buf, int offset) { }

	public static long ReadUint48(Byte[] buf, int offset) { }

	public static long ReadUint48(Stream input) { }

	public static byte ReadUint8(Stream input) { }

	public static byte ReadUint8(Byte[] buf, int offset) { }

	public static Byte[] ReadUint8Array(int count, Stream input) { }

	public static ProtocolVersion ReadVersion(Byte[] buf, int offset) { }

	public static ProtocolVersion ReadVersion(Stream input) { }

	public static int ReadVersionRaw(Stream input) { }

	public static int ReadVersionRaw(Byte[] buf, int offset) { }

	internal static void TrackHashAlgorithms(TlsHandshakeHash handshakeHash, IList supportedSignatureAlgorithms) { }

	internal static void ValidateKeyUsage(X509CertificateStructure c, int keyUsageBits) { }

	private static IList VectorOfOne(object obj) { }

	public static void VerifySupportedSignatureAlgorithm(IList supportedSignatureAlgorithms, SignatureAndHashAlgorithm signatureAlgorithm) { }

	public static void WriteGmtUnixTime(Byte[] buf, int offset) { }

	public static void WriteOpaque16(Byte[] buf, Stream output) { }

	public static void WriteOpaque24(Byte[] buf, Stream output) { }

	public static void WriteOpaque8(Byte[] buf, Stream output) { }

	public static void WriteUint16(int i, Byte[] buf, int offset) { }

	public static void WriteUint16(int i, Stream output) { }

	public static void WriteUint16Array(Int32[] uints, Byte[] buf, int offset) { }

	public static void WriteUint16Array(Int32[] uints, Stream output) { }

	public static void WriteUint16ArrayWithUint16Length(Int32[] uints, Byte[] buf, int offset) { }

	public static void WriteUint16ArrayWithUint16Length(Int32[] uints, Stream output) { }

	public static void WriteUint24(int i, Byte[] buf, int offset) { }

	public static void WriteUint24(int i, Stream output) { }

	public static void WriteUint32(long i, Stream output) { }

	public static void WriteUint32(long i, Byte[] buf, int offset) { }

	public static void WriteUint48(long i, Byte[] buf, int offset) { }

	public static void WriteUint48(long i, Stream output) { }

	public static void WriteUint64(long i, Byte[] buf, int offset) { }

	public static void WriteUint64(long i, Stream output) { }

	public static void WriteUint8(byte i, Stream output) { }

	public static void WriteUint8(byte i, Byte[] buf, int offset) { }

	public static void WriteUint8Array(Byte[] uints, Byte[] buf, int offset) { }

	public static void WriteUint8Array(Byte[] uints, Stream output) { }

	public static void WriteUint8ArrayWithUint8Length(Byte[] uints, Byte[] buf, int offset) { }

	public static void WriteUint8ArrayWithUint8Length(Byte[] uints, Stream output) { }

	public static void WriteVersion(ProtocolVersion version, Byte[] buf, int offset) { }

	public static void WriteVersion(ProtocolVersion version, Stream output) { }

}
