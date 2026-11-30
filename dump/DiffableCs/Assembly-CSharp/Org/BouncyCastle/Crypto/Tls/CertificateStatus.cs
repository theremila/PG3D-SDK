namespace Org.BouncyCastle.Crypto.Tls;

public class CertificateStatus
{
	protected readonly byte mStatusType; //Field offset: 0x10
	protected readonly object mResponse; //Field offset: 0x18

	public override object Response
	{
		 get { } //Length: 5
	}

	public override byte StatusType
	{
		 get { } //Length: 5
	}

	public CertificateStatus(byte statusType, object response) { }

	public override void Encode(Stream output) { }

	public override object get_Response() { }

	public override byte get_StatusType() { }

	public override OcspResponse GetOcspResponse() { }

	protected static bool IsCorrectType(byte statusType, object response) { }

	public static CertificateStatus Parse(Stream input) { }

}
