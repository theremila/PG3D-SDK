namespace Org.BouncyCastle.Asn1;

public class BerGenerator : Asn1Generator
{
	private bool _tagged; //Field offset: 0x18
	private bool _isExplicit; //Field offset: 0x19
	private int _tagNo; //Field offset: 0x1C

	protected BerGenerator(Stream outStream) { }

	public BerGenerator(Stream outStream, int tagNo, bool isExplicit) { }

	public virtual void AddObject(Asn1Encodable obj) { }

	public virtual void Close() { }

	public virtual Stream GetRawOutputStream() { }

	protected void WriteBerBody(Stream contentStream) { }

	protected void WriteBerEnd() { }

	protected void WriteBerHeader(int tag) { }

	private void WriteHdr(int tag) { }

}
