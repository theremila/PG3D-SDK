namespace Org.BouncyCastle.Asn1.X509;

public class GeneralNames : Asn1Encodable
{
	private readonly GeneralName[] names; //Field offset: 0x10

	public GeneralNames(GeneralName name) { }

	public GeneralNames(GeneralName[] names) { }

	private GeneralNames(Asn1Sequence seq) { }

	public static GeneralNames GetInstance(object obj) { }

	public static GeneralNames GetInstance(Asn1TaggedObject obj, bool explicitly) { }

	public GeneralName[] GetNames() { }

	public virtual Asn1Object ToAsn1Object() { }

	public virtual string ToString() { }

}
