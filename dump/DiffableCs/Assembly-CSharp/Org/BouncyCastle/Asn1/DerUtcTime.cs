namespace Org.BouncyCastle.Asn1;

public class DerUtcTime : Asn1Object
{
	private readonly string time; //Field offset: 0x10

	[Obsolete("Use 'AdjustedTimeString' property instead")]
	public string AdjustedTime
	{
		 get { } //Length: 7
	}

	public string AdjustedTimeString
	{
		 get { } //Length: 120
	}

	public string TimeString
	{
		 get { } //Length: 830
	}

	public DerUtcTime(string time) { }

	public DerUtcTime(DateTime time) { }

	internal DerUtcTime(Byte[] bytes) { }

	protected virtual bool Asn1Equals(Asn1Object asn1Object) { }

	protected virtual int Asn1GetHashCode() { }

	internal virtual void Encode(DerOutputStream derOut) { }

	public string get_AdjustedTime() { }

	public string get_AdjustedTimeString() { }

	public string get_TimeString() { }

	public static DerUtcTime GetInstance(object obj) { }

	public static DerUtcTime GetInstance(Asn1TaggedObject obj, bool isExplicit) { }

	private Byte[] GetOctets() { }

	private DateTime ParseDateString(string dateStr, string formatStr) { }

	public DateTime ToAdjustedDateTime() { }

	public DateTime ToDateTime() { }

	public virtual string ToString() { }

}
