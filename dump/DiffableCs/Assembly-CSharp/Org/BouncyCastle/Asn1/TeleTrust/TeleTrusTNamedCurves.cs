namespace Org.BouncyCastle.Asn1.TeleTrust;

public class TeleTrusTNamedCurves
{
	public class BrainpoolP160r1Holder : X9ECParametersHolder
	{
		internal static readonly X9ECParametersHolder Instance; //Field offset: 0x0

		private static BrainpoolP160r1Holder() { }

		private BrainpoolP160r1Holder() { }

		protected virtual X9ECParameters CreateParameters() { }

	}

	public class BrainpoolP160t1Holder : X9ECParametersHolder
	{
		internal static readonly X9ECParametersHolder Instance; //Field offset: 0x0

		private static BrainpoolP160t1Holder() { }

		private BrainpoolP160t1Holder() { }

		protected virtual X9ECParameters CreateParameters() { }

	}

	public class BrainpoolP192r1Holder : X9ECParametersHolder
	{
		internal static readonly X9ECParametersHolder Instance; //Field offset: 0x0

		private static BrainpoolP192r1Holder() { }

		private BrainpoolP192r1Holder() { }

		protected virtual X9ECParameters CreateParameters() { }

	}

	public class BrainpoolP192t1Holder : X9ECParametersHolder
	{
		internal static readonly X9ECParametersHolder Instance; //Field offset: 0x0

		private static BrainpoolP192t1Holder() { }

		private BrainpoolP192t1Holder() { }

		protected virtual X9ECParameters CreateParameters() { }

	}

	public class BrainpoolP224r1Holder : X9ECParametersHolder
	{
		internal static readonly X9ECParametersHolder Instance; //Field offset: 0x0

		private static BrainpoolP224r1Holder() { }

		private BrainpoolP224r1Holder() { }

		protected virtual X9ECParameters CreateParameters() { }

	}

	public class BrainpoolP224t1Holder : X9ECParametersHolder
	{
		internal static readonly X9ECParametersHolder Instance; //Field offset: 0x0

		private static BrainpoolP224t1Holder() { }

		private BrainpoolP224t1Holder() { }

		protected virtual X9ECParameters CreateParameters() { }

	}

	public class BrainpoolP256r1Holder : X9ECParametersHolder
	{
		internal static readonly X9ECParametersHolder Instance; //Field offset: 0x0

		private static BrainpoolP256r1Holder() { }

		private BrainpoolP256r1Holder() { }

		protected virtual X9ECParameters CreateParameters() { }

	}

	public class BrainpoolP256t1Holder : X9ECParametersHolder
	{
		internal static readonly X9ECParametersHolder Instance; //Field offset: 0x0

		private static BrainpoolP256t1Holder() { }

		private BrainpoolP256t1Holder() { }

		protected virtual X9ECParameters CreateParameters() { }

	}

	public class BrainpoolP320r1Holder : X9ECParametersHolder
	{
		internal static readonly X9ECParametersHolder Instance; //Field offset: 0x0

		private static BrainpoolP320r1Holder() { }

		private BrainpoolP320r1Holder() { }

		protected virtual X9ECParameters CreateParameters() { }

	}

	public class BrainpoolP320t1Holder : X9ECParametersHolder
	{
		internal static readonly X9ECParametersHolder Instance; //Field offset: 0x0

		private static BrainpoolP320t1Holder() { }

		private BrainpoolP320t1Holder() { }

		protected virtual X9ECParameters CreateParameters() { }

	}

	public class BrainpoolP384r1Holder : X9ECParametersHolder
	{
		internal static readonly X9ECParametersHolder Instance; //Field offset: 0x0

		private static BrainpoolP384r1Holder() { }

		private BrainpoolP384r1Holder() { }

		protected virtual X9ECParameters CreateParameters() { }

	}

	public class BrainpoolP384t1Holder : X9ECParametersHolder
	{
		internal static readonly X9ECParametersHolder Instance; //Field offset: 0x0

		private static BrainpoolP384t1Holder() { }

		private BrainpoolP384t1Holder() { }

		protected virtual X9ECParameters CreateParameters() { }

	}

	public class BrainpoolP512r1Holder : X9ECParametersHolder
	{
		internal static readonly X9ECParametersHolder Instance; //Field offset: 0x0

		private static BrainpoolP512r1Holder() { }

		private BrainpoolP512r1Holder() { }

		protected virtual X9ECParameters CreateParameters() { }

	}

	public class BrainpoolP512t1Holder : X9ECParametersHolder
	{
		internal static readonly X9ECParametersHolder Instance; //Field offset: 0x0

		private static BrainpoolP512t1Holder() { }

		private BrainpoolP512t1Holder() { }

		protected virtual X9ECParameters CreateParameters() { }

	}

	private static readonly IDictionary objIds; //Field offset: 0x0
	private static readonly IDictionary curves; //Field offset: 0x8
	private static readonly IDictionary names; //Field offset: 0x10

	public static IEnumerable Names
	{
		 get { } //Length: 185
	}

	private static TeleTrusTNamedCurves() { }

	public TeleTrusTNamedCurves() { }

	private static ECCurve ConfigureCurve(ECCurve curve) { }

	private static void DefineCurve(string name, DerObjectIdentifier oid, X9ECParametersHolder holder) { }

	public static IEnumerable get_Names() { }

	public static X9ECParameters GetByName(string name) { }

	public static X9ECParameters GetByOid(DerObjectIdentifier oid) { }

	public static string GetName(DerObjectIdentifier oid) { }

	public static DerObjectIdentifier GetOid(string name) { }

	public static DerObjectIdentifier GetOid(short curvesize, bool twisted) { }

}
