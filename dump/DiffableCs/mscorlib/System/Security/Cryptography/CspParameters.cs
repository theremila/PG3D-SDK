namespace System.Security.Cryptography;

[ComVisible(True)]
public sealed class CspParameters
{
	public int ProviderType; //Field offset: 0x10
	public string ProviderName; //Field offset: 0x18
	public string KeyContainerName; //Field offset: 0x20
	public int KeyNumber; //Field offset: 0x28
	private int m_flags; //Field offset: 0x2C
	private CryptoKeySecurity m_cryptoKeySecurity; //Field offset: 0x30
	private SecureString m_keyPassword; //Field offset: 0x38
	private IntPtr m_parentWindowHandle; //Field offset: 0x40

	public CryptoKeySecurity CryptoKeySecurity
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	public CspProviderFlags Flags
	{
		 get { } //Length: 4
		 set { } //Length: 223
	}

	public SecureString KeyPassword
	{
		 get { } //Length: 5
		 set { } //Length: 36
	}

	public IntPtr ParentWindowHandle
	{
		 get { } //Length: 5
		 set { } //Length: 23
	}

	public CspParameters() { }

	public CspParameters(int dwTypeIn) { }

	public CspParameters(int dwTypeIn, string strProviderNameIn) { }

	public CspParameters(int dwTypeIn, string strProviderNameIn, string strContainerNameIn) { }

	public CspParameters(int providerType, string providerName, string keyContainerName, CryptoKeySecurity cryptoKeySecurity, SecureString keyPassword) { }

	public CspParameters(int providerType, string providerName, string keyContainerName, CryptoKeySecurity cryptoKeySecurity, IntPtr parentWindowHandle) { }

	internal CspParameters(int providerType, string providerName, string keyContainerName, CspProviderFlags flags) { }

	internal CspParameters(CspParameters parameters) { }

	public CryptoKeySecurity get_CryptoKeySecurity() { }

	public CspProviderFlags get_Flags() { }

	public SecureString get_KeyPassword() { }

	public IntPtr get_ParentWindowHandle() { }

	public void set_CryptoKeySecurity(CryptoKeySecurity value) { }

	public void set_Flags(CspProviderFlags value) { }

	public void set_KeyPassword(SecureString value) { }

	public void set_ParentWindowHandle(IntPtr value) { }

}
