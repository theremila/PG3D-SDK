namespace Org.BouncyCastle.Asn1.X509;

public class DistributionPoint : Asn1Encodable
{
	internal readonly DistributionPointName distributionPoint; //Field offset: 0x10
	internal readonly ReasonFlags reasons; //Field offset: 0x18
	internal readonly GeneralNames cRLIssuer; //Field offset: 0x20

	public GeneralNames CrlIssuer
	{
		 get { } //Length: 5
	}

	public DistributionPointName DistributionPointName
	{
		 get { } //Length: 5
	}

	public ReasonFlags Reasons
	{
		 get { } //Length: 5
	}

	private DistributionPoint(Asn1Sequence seq) { }

	public DistributionPoint(DistributionPointName distributionPointName, ReasonFlags reasons, GeneralNames crlIssuer) { }

	private void appendObject(StringBuilder buf, string sep, string name, string val) { }

	public GeneralNames get_CrlIssuer() { }

	public DistributionPointName get_DistributionPointName() { }

	public ReasonFlags get_Reasons() { }

	public static DistributionPoint GetInstance(Asn1TaggedObject obj, bool explicitly) { }

	public static DistributionPoint GetInstance(object obj) { }

	public virtual Asn1Object ToAsn1Object() { }

	public virtual string ToString() { }

}
