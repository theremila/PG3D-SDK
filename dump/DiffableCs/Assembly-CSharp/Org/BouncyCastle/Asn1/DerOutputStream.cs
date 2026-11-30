namespace Org.BouncyCastle.Asn1;

public class DerOutputStream : FilterStream
{

	public DerOutputStream(Stream os) { }

	internal void WriteEncoded(int tag, Byte[] bytes) { }

	internal void WriteEncoded(int tag, byte first, Byte[] bytes) { }

	internal void WriteEncoded(int tag, Byte[] bytes, int offset, int length) { }

	internal void WriteEncoded(int flags, int tagNo, Byte[] bytes) { }

	private void WriteLength(int length) { }

	protected void WriteNull() { }

	[Obsolete("Use version taking an Asn1Encodable arg instead")]
	public override void WriteObject(object obj) { }

	public override void WriteObject(Asn1Encodable obj) { }

	public override void WriteObject(Asn1Object obj) { }

	internal void WriteTag(int flags, int tagNo) { }

}
