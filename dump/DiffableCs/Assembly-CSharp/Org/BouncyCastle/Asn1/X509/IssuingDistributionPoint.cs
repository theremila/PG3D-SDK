namespace Org.BouncyCastle.Asn1.X509;

public class IssuingDistributionPoint : Asn1Encodable
{
	private readonly DistributionPointName _distributionPoint; //Field offset: 0x10
	private readonly bool _onlyContainsUserCerts; //Field offset: 0x18
	private readonly bool _onlyContainsCACerts; //Field offset: 0x19
	private readonly ReasonFlags _onlySomeReasons; //Field offset: 0x20
	private readonly bool _indirectCRL; //Field offset: 0x28
	private readonly bool _onlyContainsAttributeCerts; //Field offset: 0x29
	private readonly Asn1Sequence seq; //Field offset: 0x30

	public DistributionPointName DistributionPoint
	{
		 get { } //Length: 5
	}

	public bool IsIndirectCrl
	{
		 get { } //Length: 5
	}

	public bool OnlyContainsAttributeCerts
	{
		 get { } //Length: 5
	}

	public bool OnlyContainsCACerts
	{
		 get { } //Length: 5
	}

	public bool OnlyContainsUserCerts
	{
		 get { } //Length: 5
	}

	public ReasonFlags OnlySomeReasons
	{
		 get { } //Length: 5
	}

	public IssuingDistributionPoint(DistributionPointName distributionPoint, bool onlyContainsUserCerts, bool onlyContainsCACerts, ReasonFlags onlySomeReasons, bool indirectCRL, bool onlyContainsAttributeCerts) { }

	private IssuingDistributionPoint(Asn1Sequence seq) { }

	private void appendObject(StringBuilder buf, string sep, string name, string val) { }

	public DistributionPointName get_DistributionPoint() { }

	public bool get_IsIndirectCrl() { }

	public bool get_OnlyContainsAttributeCerts() { }

	public bool get_OnlyContainsCACerts() { }

	public bool get_OnlyContainsUserCerts() { }

	public ReasonFlags get_OnlySomeReasons() { }

	public static IssuingDistributionPoint GetInstance(Asn1TaggedObject obj, bool explicitly) { }

	public static IssuingDistributionPoint GetInstance(object obj) { }

	public virtual Asn1Object ToAsn1Object() { }

	public virtual string ToString() { }

}
