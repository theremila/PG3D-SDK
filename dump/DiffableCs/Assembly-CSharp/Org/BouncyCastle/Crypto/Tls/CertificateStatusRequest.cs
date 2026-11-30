namespace Org.BouncyCastle.Crypto.Tls;

public class CertificateStatusRequest
{
	protected readonly byte mStatusType; //Field offset: 0x10
	protected readonly object mRequest; //Field offset: 0x18

	public override object Request
	{
		 get { } //Length: 5
	}

	public override byte StatusType
	{
		 get { } //Length: 5
	}

	public CertificateStatusRequest(byte statusType, object request) { }

	public override void Encode(Stream output) { }

	public override object get_Request() { }

	public override byte get_StatusType() { }

	public override OcspStatusRequest GetOcspStatusRequest() { }

	protected static bool IsCorrectType(byte statusType, object request) { }

	public static CertificateStatusRequest Parse(Stream input) { }

}
