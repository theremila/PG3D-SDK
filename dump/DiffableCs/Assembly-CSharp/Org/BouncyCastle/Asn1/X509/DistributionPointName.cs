namespace Org.BouncyCastle.Asn1.X509;

public class DistributionPointName : Asn1Encodable, IAsn1Choice
{
	public const int FullName; //Field offset: 0x0
	public const int NameRelativeToCrlIssuer; //Field offset: 0x0
	internal readonly Asn1Encodable name; //Field offset: 0x10
	internal readonly int type; //Field offset: 0x18

	public Asn1Encodable Name
	{
		 get { } //Length: 5
	}

	public int PointType
	{
		 get { } //Length: 4
	}

	public DistributionPointName(int type, Asn1Encodable name) { }

	public DistributionPointName(GeneralNames name) { }

	public DistributionPointName(Asn1TaggedObject obj) { }

	private void appendObject(StringBuilder buf, string sep, string name, string val) { }

	public Asn1Encodable get_Name() { }

	public int get_PointType() { }

	public static DistributionPointName GetInstance(Asn1TaggedObject obj, bool explicitly) { }

	public static DistributionPointName GetInstance(object obj) { }

	public virtual Asn1Object ToAsn1Object() { }

	public virtual string ToString() { }

}
