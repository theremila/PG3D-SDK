namespace Org.BouncyCastle.Asn1;

public class DerObjectIdentifier : Asn1Object
{
	private const long LONG_LIMIT; //Field offset: 0x0
	private static readonly DerObjectIdentifier[] cache; //Field offset: 0x0
	private readonly string identifier; //Field offset: 0x10
	private Byte[] body; //Field offset: 0x18

	public string Id
	{
		 get { } //Length: 5
	}

	private static DerObjectIdentifier() { }

	public DerObjectIdentifier(string identifier) { }

	internal DerObjectIdentifier(DerObjectIdentifier oid, string branchID) { }

	internal DerObjectIdentifier(Byte[] bytes) { }

	protected virtual bool Asn1Equals(Asn1Object asn1Object) { }

	protected virtual int Asn1GetHashCode() { }

	public override DerObjectIdentifier Branch(string branchID) { }

	private void DoOutput(MemoryStream bOut) { }

	internal virtual void Encode(DerOutputStream derOut) { }

	internal static DerObjectIdentifier FromOctetString(Byte[] enc) { }

	public string get_Id() { }

	internal Byte[] GetBody() { }

	public static DerObjectIdentifier GetInstance(Asn1TaggedObject obj, bool explicitly) { }

	public static DerObjectIdentifier GetInstance(object obj) { }

	private static bool IsValidBranchID(string branchID, int start) { }

	private static bool IsValidIdentifier(string identifier) { }

	private static string MakeOidStringFromBytes(Byte[] bytes) { }

	public override bool On(DerObjectIdentifier stem) { }

	public virtual string ToString() { }

	private void WriteField(Stream outputStream, long fieldValue) { }

	private void WriteField(Stream outputStream, BigInteger fieldValue) { }

}
