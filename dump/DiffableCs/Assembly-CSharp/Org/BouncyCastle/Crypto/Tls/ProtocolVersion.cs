namespace Org.BouncyCastle.Crypto.Tls;

public sealed class ProtocolVersion
{
	public static readonly ProtocolVersion SSLv3; //Field offset: 0x0
	public static readonly ProtocolVersion TLSv10; //Field offset: 0x8
	public static readonly ProtocolVersion TLSv11; //Field offset: 0x10
	public static readonly ProtocolVersion TLSv12; //Field offset: 0x18
	public static readonly ProtocolVersion DTLSv10; //Field offset: 0x20
	public static readonly ProtocolVersion DTLSv12; //Field offset: 0x28
	private readonly int version; //Field offset: 0x10
	private readonly string name; //Field offset: 0x18

	public int FullVersion
	{
		 get { } //Length: 4
	}

	public bool IsDtls
	{
		 get { } //Length: 17
	}

	public bool IsSsl
	{
		 get { } //Length: 87
	}

	public bool IsTls
	{
		 get { } //Length: 17
	}

	public int MajorVersion
	{
		 get { } //Length: 7
	}

	public int MinorVersion
	{
		 get { } //Length: 5
	}

	private static ProtocolVersion() { }

	private ProtocolVersion(int v, string name) { }

	public virtual bool Equals(object other) { }

	public bool Equals(ProtocolVersion other) { }

	public static ProtocolVersion Get(int major, int minor) { }

	public int get_FullVersion() { }

	public bool get_IsDtls() { }

	public bool get_IsSsl() { }

	public bool get_IsTls() { }

	public int get_MajorVersion() { }

	public int get_MinorVersion() { }

	public ProtocolVersion GetEquivalentTLSVersion() { }

	public virtual int GetHashCode() { }

	private static ProtocolVersion GetUnknownVersion(int major, int minor, string prefix) { }

	public bool IsEqualOrEarlierVersionOf(ProtocolVersion version) { }

	public bool IsLaterVersionOf(ProtocolVersion version) { }

	public virtual string ToString() { }

}
