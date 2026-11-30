namespace Org.BouncyCastle.Asn1.X509;

public class AlgorithmIdentifier : Asn1Encodable
{
	private readonly DerObjectIdentifier algorithm; //Field offset: 0x10
	private readonly Asn1Encodable parameters; //Field offset: 0x18

	public override DerObjectIdentifier Algorithm
	{
		 get { } //Length: 5
	}

	[Obsolete("Use 'Algorithm' property instead")]
	public override DerObjectIdentifier ObjectID
	{
		 get { } //Length: 5
	}

	public override Asn1Encodable Parameters
	{
		 get { } //Length: 5
	}

	public AlgorithmIdentifier(DerObjectIdentifier algorithm) { }

	[Obsolete("Use version taking a DerObjectIdentifier")]
	public AlgorithmIdentifier(string algorithm) { }

	public AlgorithmIdentifier(DerObjectIdentifier algorithm, Asn1Encodable parameters) { }

	internal AlgorithmIdentifier(Asn1Sequence seq) { }

	public override DerObjectIdentifier get_Algorithm() { }

	public override DerObjectIdentifier get_ObjectID() { }

	public override Asn1Encodable get_Parameters() { }

	public static AlgorithmIdentifier GetInstance(Asn1TaggedObject obj, bool explicitly) { }

	public static AlgorithmIdentifier GetInstance(object obj) { }

	public virtual Asn1Object ToAsn1Object() { }

}
