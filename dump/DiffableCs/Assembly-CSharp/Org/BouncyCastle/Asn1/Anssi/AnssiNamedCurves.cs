namespace Org.BouncyCastle.Asn1.Anssi;

public class AnssiNamedCurves
{
	public class Frp256v1Holder : X9ECParametersHolder
	{
		internal static readonly X9ECParametersHolder Instance; //Field offset: 0x0

		private static Frp256v1Holder() { }

		private Frp256v1Holder() { }

		protected virtual X9ECParameters CreateParameters() { }

	}

	private static readonly IDictionary objIds; //Field offset: 0x0
	private static readonly IDictionary curves; //Field offset: 0x8
	private static readonly IDictionary names; //Field offset: 0x10

	public static IEnumerable Names
	{
		 get { } //Length: 185
	}

	private static AnssiNamedCurves() { }

	public AnssiNamedCurves() { }

	private static ECCurve ConfigureCurve(ECCurve curve) { }

	private static void DefineCurve(string name, DerObjectIdentifier oid, X9ECParametersHolder holder) { }

	private static BigInteger FromHex(string hex) { }

	public static IEnumerable get_Names() { }

	public static X9ECParameters GetByName(string name) { }

	public static X9ECParameters GetByOid(DerObjectIdentifier oid) { }

	public static string GetName(DerObjectIdentifier oid) { }

	public static DerObjectIdentifier GetOid(string name) { }

}
