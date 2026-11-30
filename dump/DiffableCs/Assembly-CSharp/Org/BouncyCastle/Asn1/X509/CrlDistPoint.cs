namespace Org.BouncyCastle.Asn1.X509;

public class CrlDistPoint : Asn1Encodable
{
	internal readonly Asn1Sequence seq; //Field offset: 0x10

	private CrlDistPoint(Asn1Sequence seq) { }

	public CrlDistPoint(DistributionPoint[] points) { }

	public DistributionPoint[] GetDistributionPoints() { }

	public static CrlDistPoint GetInstance(Asn1TaggedObject obj, bool explicitly) { }

	public static CrlDistPoint GetInstance(object obj) { }

	public virtual Asn1Object ToAsn1Object() { }

	public virtual string ToString() { }

}
