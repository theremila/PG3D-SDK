namespace Org.BouncyCastle.Crypto.Tls;

public abstract class TlsExtensionsUtilities
{

	protected TlsExtensionsUtilities() { }

	public static void AddEncryptThenMacExtension(IDictionary extensions) { }

	public static void AddExtendedMasterSecretExtension(IDictionary extensions) { }

	public static void AddHeartbeatExtension(IDictionary extensions, HeartbeatExtension heartbeatExtension) { }

	public static void AddMaxFragmentLengthExtension(IDictionary extensions, byte maxFragmentLength) { }

	public static void AddPaddingExtension(IDictionary extensions, int dataLength) { }

	public static void AddServerNameExtension(IDictionary extensions, ServerNameList serverNameList) { }

	public static void AddStatusRequestExtension(IDictionary extensions, CertificateStatusRequest statusRequest) { }

	public static void AddTruncatedHMacExtension(IDictionary extensions) { }

	public static Byte[] CreateEmptyExtensionData() { }

	public static Byte[] CreateEncryptThenMacExtension() { }

	public static Byte[] CreateExtendedMasterSecretExtension() { }

	public static Byte[] CreateHeartbeatExtension(HeartbeatExtension heartbeatExtension) { }

	public static Byte[] CreateMaxFragmentLengthExtension(byte maxFragmentLength) { }

	public static Byte[] CreatePaddingExtension(int dataLength) { }

	public static Byte[] CreateServerNameExtension(ServerNameList serverNameList) { }

	public static Byte[] CreateStatusRequestExtension(CertificateStatusRequest statusRequest) { }

	public static Byte[] CreateTruncatedHMacExtension() { }

	public static IDictionary EnsureExtensionsInitialised(IDictionary extensions) { }

	public static HeartbeatExtension GetHeartbeatExtension(IDictionary extensions) { }

	public static short GetMaxFragmentLengthExtension(IDictionary extensions) { }

	public static int GetPaddingExtension(IDictionary extensions) { }

	public static ServerNameList GetServerNameExtension(IDictionary extensions) { }

	public static CertificateStatusRequest GetStatusRequestExtension(IDictionary extensions) { }

	public static bool HasEncryptThenMacExtension(IDictionary extensions) { }

	public static bool HasExtendedMasterSecretExtension(IDictionary extensions) { }

	public static bool HasTruncatedHMacExtension(IDictionary extensions) { }

	private static bool ReadEmptyExtensionData(Byte[] extensionData) { }

	public static bool ReadEncryptThenMacExtension(Byte[] extensionData) { }

	public static bool ReadExtendedMasterSecretExtension(Byte[] extensionData) { }

	public static HeartbeatExtension ReadHeartbeatExtension(Byte[] extensionData) { }

	public static short ReadMaxFragmentLengthExtension(Byte[] extensionData) { }

	public static int ReadPaddingExtension(Byte[] extensionData) { }

	public static ServerNameList ReadServerNameExtension(Byte[] extensionData) { }

	public static CertificateStatusRequest ReadStatusRequestExtension(Byte[] extensionData) { }

	public static bool ReadTruncatedHMacExtension(Byte[] extensionData) { }

}
