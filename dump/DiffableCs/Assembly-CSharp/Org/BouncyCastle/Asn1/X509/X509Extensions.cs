namespace Org.BouncyCastle.Asn1.X509;

public class X509Extensions : Asn1Encodable
{
	public static readonly DerObjectIdentifier SubjectDirectoryAttributes; //Field offset: 0x0
	public static readonly DerObjectIdentifier SubjectKeyIdentifier; //Field offset: 0x8
	public static readonly DerObjectIdentifier KeyUsage; //Field offset: 0x10
	public static readonly DerObjectIdentifier PrivateKeyUsagePeriod; //Field offset: 0x18
	public static readonly DerObjectIdentifier SubjectAlternativeName; //Field offset: 0x20
	public static readonly DerObjectIdentifier IssuerAlternativeName; //Field offset: 0x28
	public static readonly DerObjectIdentifier BasicConstraints; //Field offset: 0x30
	public static readonly DerObjectIdentifier CrlNumber; //Field offset: 0x38
	public static readonly DerObjectIdentifier ReasonCode; //Field offset: 0x40
	public static readonly DerObjectIdentifier InstructionCode; //Field offset: 0x48
	public static readonly DerObjectIdentifier InvalidityDate; //Field offset: 0x50
	public static readonly DerObjectIdentifier DeltaCrlIndicator; //Field offset: 0x58
	public static readonly DerObjectIdentifier IssuingDistributionPoint; //Field offset: 0x60
	public static readonly DerObjectIdentifier CertificateIssuer; //Field offset: 0x68
	public static readonly DerObjectIdentifier NameConstraints; //Field offset: 0x70
	public static readonly DerObjectIdentifier CrlDistributionPoints; //Field offset: 0x78
	public static readonly DerObjectIdentifier CertificatePolicies; //Field offset: 0x80
	public static readonly DerObjectIdentifier PolicyMappings; //Field offset: 0x88
	public static readonly DerObjectIdentifier AuthorityKeyIdentifier; //Field offset: 0x90
	public static readonly DerObjectIdentifier PolicyConstraints; //Field offset: 0x98
	public static readonly DerObjectIdentifier ExtendedKeyUsage; //Field offset: 0xA0
	public static readonly DerObjectIdentifier FreshestCrl; //Field offset: 0xA8
	public static readonly DerObjectIdentifier InhibitAnyPolicy; //Field offset: 0xB0
	public static readonly DerObjectIdentifier AuthorityInfoAccess; //Field offset: 0xB8
	public static readonly DerObjectIdentifier SubjectInfoAccess; //Field offset: 0xC0
	public static readonly DerObjectIdentifier LogoType; //Field offset: 0xC8
	public static readonly DerObjectIdentifier BiometricInfo; //Field offset: 0xD0
	public static readonly DerObjectIdentifier QCStatements; //Field offset: 0xD8
	public static readonly DerObjectIdentifier AuditIdentity; //Field offset: 0xE0
	public static readonly DerObjectIdentifier NoRevAvail; //Field offset: 0xE8
	public static readonly DerObjectIdentifier TargetInformation; //Field offset: 0xF0
	private readonly IDictionary extensions; //Field offset: 0x10
	private readonly IList ordering; //Field offset: 0x18

	public IEnumerable ExtensionOids
	{
		 get { } //Length: 88
	}

	private static X509Extensions() { }

	private X509Extensions(Asn1Sequence seq) { }

	public X509Extensions(IDictionary extensions) { }

	public X509Extensions(IList ordering, IDictionary extensions) { }

	public X509Extensions(IList oids, IList values) { }

	[Obsolete]
	public X509Extensions(Hashtable extensions) { }

	[Obsolete]
	public X509Extensions(ArrayList ordering, Hashtable extensions) { }

	[Obsolete]
	public X509Extensions(ArrayList oids, ArrayList values) { }

	public bool Equivalent(X509Extensions other) { }

	public IEnumerable get_ExtensionOids() { }

	public DerObjectIdentifier[] GetCriticalExtensionOids() { }

	public X509Extension GetExtension(DerObjectIdentifier oid) { }

	private DerObjectIdentifier[] GetExtensionOids(bool isCritical) { }

	public DerObjectIdentifier[] GetExtensionOids() { }

	public static X509Extensions GetInstance(Asn1TaggedObject obj, bool explicitly) { }

	public static X509Extensions GetInstance(object obj) { }

	public DerObjectIdentifier[] GetNonCriticalExtensionOids() { }

	[Obsolete("Use ExtensionOids IEnumerable property")]
	public IEnumerator Oids() { }

	public virtual Asn1Object ToAsn1Object() { }

	private static DerObjectIdentifier[] ToOidArray(IList oids) { }

}
