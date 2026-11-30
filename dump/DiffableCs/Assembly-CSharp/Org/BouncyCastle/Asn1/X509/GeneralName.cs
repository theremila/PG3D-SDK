namespace Org.BouncyCastle.Asn1.X509;

public class GeneralName : Asn1Encodable, IAsn1Choice
{
	public const int OtherName; //Field offset: 0x0
	public const int Rfc822Name; //Field offset: 0x0
	public const int DnsName; //Field offset: 0x0
	public const int X400Address; //Field offset: 0x0
	public const int DirectoryName; //Field offset: 0x0
	public const int EdiPartyName; //Field offset: 0x0
	public const int UniformResourceIdentifier; //Field offset: 0x0
	public const int IPAddress; //Field offset: 0x0
	public const int RegisteredID; //Field offset: 0x0
	internal readonly Asn1Encodable obj; //Field offset: 0x10
	internal readonly int tag; //Field offset: 0x18

	public Asn1Encodable Name
	{
		 get { } //Length: 5
	}

	public int TagNo
	{
		 get { } //Length: 4
	}

	public GeneralName(X509Name directoryName) { }

	public GeneralName(Asn1Object name, int tag) { }

	public GeneralName(int tag, Asn1Encodable name) { }

	public GeneralName(int tag, string name) { }

	private void copyInts(Int32[] parsedIp, Byte[] addr, int offSet) { }

	public Asn1Encodable get_Name() { }

	public int get_TagNo() { }

	public static GeneralName GetInstance(object obj) { }

	public static GeneralName GetInstance(Asn1TaggedObject tagObj, bool explicitly) { }

	private void parseIPv4(string ip, Byte[] addr, int offset) { }

	private void parseIPv4Mask(string mask, Byte[] addr, int offset) { }

	private Int32[] parseIPv6(string ip) { }

	private Int32[] parseMask(string mask) { }

	public virtual Asn1Object ToAsn1Object() { }

	private Byte[] toGeneralNameEncoding(string ip) { }

	public virtual string ToString() { }

}
