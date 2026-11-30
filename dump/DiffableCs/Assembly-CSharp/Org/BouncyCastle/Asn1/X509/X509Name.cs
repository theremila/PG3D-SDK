namespace Org.BouncyCastle.Asn1.X509;

public class X509Name : Asn1Encodable
{
	public static readonly DerObjectIdentifier C; //Field offset: 0x0
	public static readonly DerObjectIdentifier O; //Field offset: 0x8
	public static readonly DerObjectIdentifier OU; //Field offset: 0x10
	public static readonly DerObjectIdentifier T; //Field offset: 0x18
	public static readonly DerObjectIdentifier CN; //Field offset: 0x20
	public static readonly DerObjectIdentifier Street; //Field offset: 0x28
	public static readonly DerObjectIdentifier SerialNumber; //Field offset: 0x30
	public static readonly DerObjectIdentifier L; //Field offset: 0x38
	public static readonly DerObjectIdentifier ST; //Field offset: 0x40
	public static readonly DerObjectIdentifier Surname; //Field offset: 0x48
	public static readonly DerObjectIdentifier GivenName; //Field offset: 0x50
	public static readonly DerObjectIdentifier Initials; //Field offset: 0x58
	public static readonly DerObjectIdentifier Generation; //Field offset: 0x60
	public static readonly DerObjectIdentifier UniqueIdentifier; //Field offset: 0x68
	public static readonly DerObjectIdentifier BusinessCategory; //Field offset: 0x70
	public static readonly DerObjectIdentifier PostalCode; //Field offset: 0x78
	public static readonly DerObjectIdentifier DnQualifier; //Field offset: 0x80
	public static readonly DerObjectIdentifier Pseudonym; //Field offset: 0x88
	public static readonly DerObjectIdentifier DateOfBirth; //Field offset: 0x90
	public static readonly DerObjectIdentifier PlaceOfBirth; //Field offset: 0x98
	public static readonly DerObjectIdentifier Gender; //Field offset: 0xA0
	public static readonly DerObjectIdentifier CountryOfCitizenship; //Field offset: 0xA8
	public static readonly DerObjectIdentifier CountryOfResidence; //Field offset: 0xB0
	public static readonly DerObjectIdentifier NameAtBirth; //Field offset: 0xB8
	public static readonly DerObjectIdentifier PostalAddress; //Field offset: 0xC0
	public static readonly DerObjectIdentifier DmdName; //Field offset: 0xC8
	public static readonly DerObjectIdentifier TelephoneNumber; //Field offset: 0xD0
	public static readonly DerObjectIdentifier Name; //Field offset: 0xD8
	public static readonly DerObjectIdentifier EmailAddress; //Field offset: 0xE0
	public static readonly DerObjectIdentifier UnstructuredName; //Field offset: 0xE8
	public static readonly DerObjectIdentifier UnstructuredAddress; //Field offset: 0xF0
	public static readonly DerObjectIdentifier E; //Field offset: 0xF8
	public static readonly DerObjectIdentifier DC; //Field offset: 0x100
	public static readonly DerObjectIdentifier UID; //Field offset: 0x108
	private static readonly Boolean[] defaultReverse; //Field offset: 0x110
	public static readonly Hashtable DefaultSymbols; //Field offset: 0x118
	public static readonly Hashtable RFC2253Symbols; //Field offset: 0x120
	public static readonly Hashtable RFC1779Symbols; //Field offset: 0x128
	public static readonly Hashtable DefaultLookup; //Field offset: 0x130
	private readonly IList ordering; //Field offset: 0x10
	private readonly X509NameEntryConverter converter; //Field offset: 0x18
	private IList values; //Field offset: 0x20
	private IList added; //Field offset: 0x28
	private Asn1Sequence seq; //Field offset: 0x30

	public static bool DefaultReverse
	{
		 get { } //Length: 111
		 set { } //Length: 113
	}

	private static X509Name() { }

	public X509Name(bool reverse, IDictionary lookUp, string dirName) { }

	public X509Name(bool reverse, IDictionary lookUp, string dirName, X509NameEntryConverter converter) { }

	public X509Name(bool reverse, string dirName, X509NameEntryConverter converter) { }

	public X509Name(bool reverse, string dirName) { }

	public X509Name(string dirName, X509NameEntryConverter converter) { }

	public X509Name(string dirName) { }

	public X509Name(IList oids, IList values, X509NameEntryConverter converter) { }

	public X509Name(IList oids, IList values) { }

	public X509Name(IList ordering, IDictionary attributes) { }

	protected X509Name(Asn1Sequence seq) { }

	protected X509Name() { }

	public X509Name(IList ordering, IDictionary attributes, X509NameEntryConverter converter) { }

	private void AppendValue(StringBuilder buf, IDictionary oidSymbols, DerObjectIdentifier oid, string val) { }

	private static string canonicalize(string s) { }

	private static Asn1Object decodeObject(string v) { }

	private DerObjectIdentifier DecodeOid(string name, IDictionary lookUp) { }

	public bool Equivalent(X509Name other) { }

	public bool Equivalent(X509Name other, bool inOrder) { }

	private static bool equivalentStrings(string s1, string s2) { }

	public static bool get_DefaultReverse() { }

	public static X509Name GetInstance(object obj) { }

	public static X509Name GetInstance(Asn1TaggedObject obj, bool explicitly) { }

	public IList GetOidList() { }

	public IList GetValueList() { }

	public IList GetValueList(DerObjectIdentifier oid) { }

	public static void set_DefaultReverse(bool value) { }

	private static string stripInternalSpaces(string str) { }

	public virtual Asn1Object ToAsn1Object() { }

	public string ToString(bool reverse, IDictionary oidSymbols) { }

	public virtual string ToString() { }

}
