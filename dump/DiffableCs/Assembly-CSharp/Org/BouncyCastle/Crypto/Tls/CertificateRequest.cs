namespace Org.BouncyCastle.Crypto.Tls;

public class CertificateRequest
{
	protected readonly Byte[] mCertificateTypes; //Field offset: 0x10
	protected readonly IList mSupportedSignatureAlgorithms; //Field offset: 0x18
	protected readonly IList mCertificateAuthorities; //Field offset: 0x20

	public override IList CertificateAuthorities
	{
		 get { } //Length: 5
	}

	public override Byte[] CertificateTypes
	{
		 get { } //Length: 5
	}

	public override IList SupportedSignatureAlgorithms
	{
		 get { } //Length: 5
	}

	public CertificateRequest(Byte[] certificateTypes, IList supportedSignatureAlgorithms, IList certificateAuthorities) { }

	public override void Encode(Stream output) { }

	public override IList get_CertificateAuthorities() { }

	public override Byte[] get_CertificateTypes() { }

	public override IList get_SupportedSignatureAlgorithms() { }

	public static CertificateRequest Parse(TlsContext context, Stream input) { }

}
