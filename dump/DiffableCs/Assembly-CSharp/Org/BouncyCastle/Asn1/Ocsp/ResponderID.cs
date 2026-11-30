namespace Org.BouncyCastle.Asn1.Ocsp;

public class ResponderID : Asn1Encodable, IAsn1Choice
{
	private readonly Asn1Encodable id; //Field offset: 0x10

	public override X509Name Name
	{
		 get { } //Length: 149
	}

	public ResponderID(Asn1OctetString id) { }

	public ResponderID(X509Name id) { }

	public override X509Name get_Name() { }

	public static ResponderID GetInstance(object obj) { }

	public static ResponderID GetInstance(Asn1TaggedObject obj, bool isExplicit) { }

	public override Byte[] GetKeyHash() { }

	public virtual Asn1Object ToAsn1Object() { }

}
