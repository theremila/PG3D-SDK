namespace Org.BouncyCastle.Asn1;

public class Asn1OutputStream : DerOutputStream
{

	public Asn1OutputStream(Stream os) { }

	[Obsolete("Use version taking an Asn1Encodable arg instead")]
	public virtual void WriteObject(object obj) { }

}
