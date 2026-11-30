namespace WebSocketSharp.Net;

public class ClientSslConfiguration : SslConfiguration
{
	private X509CertificateCollection _certs; //Field offset: 0x28
	private string _host; //Field offset: 0x30

	public X509CertificateCollection ClientCertificates
	{
		 get { } //Length: 7
	}

	public LocalCertificateSelectionCallback ClientCertificateSelectionCallback
	{
		 get { } //Length: 220
	}

	public RemoteCertificateValidationCallback ServerCertificateValidationCallback
	{
		 get { } //Length: 227
	}

	public string TargetHost
	{
		 get { } //Length: 7
	}

	public ClientSslConfiguration(string targetHost) { }

	public ClientSslConfiguration(string targetHost, X509CertificateCollection clientCertificates, SslProtocols enabledSslProtocols, bool checkCertificateRevocation) { }

	public X509CertificateCollection get_ClientCertificates() { }

	public LocalCertificateSelectionCallback get_ClientCertificateSelectionCallback() { }

	public RemoteCertificateValidationCallback get_ServerCertificateValidationCallback() { }

	public string get_TargetHost() { }

}
