namespace Org.BouncyCastle.Asn1;

public class DerSetGenerator : DerGenerator
{
	private readonly MemoryStream _bOut; //Field offset: 0x20

	public DerSetGenerator(Stream outStream) { }

	public DerSetGenerator(Stream outStream, int tagNo, bool isExplicit) { }

	public virtual void AddObject(Asn1Encodable obj) { }

	public virtual void Close() { }

	public virtual Stream GetRawOutputStream() { }

}
