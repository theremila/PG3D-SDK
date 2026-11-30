namespace Org.BouncyCastle.Asn1.Ocsp;

public class OcspResponseStatus : DerEnumerated
{
	public const int Successful; //Field offset: 0x0
	public const int MalformedRequest; //Field offset: 0x0
	public const int InternalError; //Field offset: 0x0
	public const int TryLater; //Field offset: 0x0
	public const int SignatureRequired; //Field offset: 0x0
	public const int Unauthorized; //Field offset: 0x0

	public OcspResponseStatus(int value) { }

	public OcspResponseStatus(DerEnumerated value) { }

}
