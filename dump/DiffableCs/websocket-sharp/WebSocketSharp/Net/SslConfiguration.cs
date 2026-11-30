namespace WebSocketSharp.Net;

public abstract class SslConfiguration
{
	[CompilerGenerated]
	private static LocalCertificateSelectionCallback CS$<>9__CachedAnonymousMethodDelegate1; //Field offset: 0x0
	[CompilerGenerated]
	private static RemoteCertificateValidationCallback CS$<>9__CachedAnonymousMethodDelegate3; //Field offset: 0x8
	private LocalCertificateSelectionCallback _certSelectionCallback; //Field offset: 0x10
	private RemoteCertificateValidationCallback _certValidationCallback; //Field offset: 0x18
	private bool _checkCertRevocation; //Field offset: 0x20
	private SslProtocols _enabledProtocols; //Field offset: 0x24

	protected LocalCertificateSelectionCallback CertificateSelectionCallback
	{
		 get { } //Length: 220
	}

	protected RemoteCertificateValidationCallback CertificateValidationCallback
	{
		 get { } //Length: 227
	}

	public bool CheckCertificateRevocation
	{
		 get { } //Length: 7
	}

	public SslProtocols EnabledSslProtocols
	{
		 get { } //Length: 6
		 set { } //Length: 4
	}

	protected SslConfiguration(SslProtocols enabledSslProtocols, bool checkCertificateRevocation) { }

	[CompilerGenerated]
	private static X509Certificate <get_CertificateSelectionCallback>b__0(object sender, string targetHost, X509CertificateCollection localCertificates, X509Certificate remoteCertificate, String[] acceptableIssuers) { }

	[CompilerGenerated]
	private static bool <get_CertificateValidationCallback>b__2(object sender, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors) { }

	protected LocalCertificateSelectionCallback get_CertificateSelectionCallback() { }

	protected RemoteCertificateValidationCallback get_CertificateValidationCallback() { }

	public bool get_CheckCertificateRevocation() { }

	public SslProtocols get_EnabledSslProtocols() { }

	public void set_EnabledSslProtocols(SslProtocols value) { }

}
