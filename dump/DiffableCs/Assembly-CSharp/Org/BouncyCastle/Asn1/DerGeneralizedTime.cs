namespace Org.BouncyCastle.Asn1;

public class DerGeneralizedTime : Asn1Object
{
	private readonly string time; //Field offset: 0x10

	private bool HasFractionalSeconds
	{
		private get { } //Length: 42
	}

	public string TimeString
	{
		 get { } //Length: 5
	}

	public DerGeneralizedTime(string time) { }

	public DerGeneralizedTime(DateTime time) { }

	internal DerGeneralizedTime(Byte[] bytes) { }

	protected virtual bool Asn1Equals(Asn1Object asn1Object) { }

	protected virtual int Asn1GetHashCode() { }

	private string CalculateGmtOffset() { }

	private static string Convert(int time) { }

	internal virtual void Encode(DerOutputStream derOut) { }

	private string FString(int count) { }

	private bool get_HasFractionalSeconds() { }

	public string get_TimeString() { }

	public static DerGeneralizedTime GetInstance(Asn1TaggedObject obj, bool isExplicit) { }

	public static DerGeneralizedTime GetInstance(object obj) { }

	private Byte[] GetOctets() { }

	public string GetTime() { }

	private DateTime ParseDateString(string s, string format, bool makeUniversal) { }

	public DateTime ToDateTime() { }

}
