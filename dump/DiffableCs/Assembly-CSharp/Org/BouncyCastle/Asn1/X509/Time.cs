namespace Org.BouncyCastle.Asn1.X509;

public class Time : Asn1Encodable, IAsn1Choice
{
	private readonly Asn1Object time; //Field offset: 0x10

	public Time(Asn1Object time) { }

	public Time(DateTime date) { }

	public static Time GetInstance(Asn1TaggedObject obj, bool explicitly) { }

	public static Time GetInstance(object obj) { }

	public string GetTime() { }

	public virtual Asn1Object ToAsn1Object() { }

	public DateTime ToDateTime() { }

	public virtual string ToString() { }

}
