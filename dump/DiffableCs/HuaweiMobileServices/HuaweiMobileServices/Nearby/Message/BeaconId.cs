namespace HuaweiMobileServices.Nearby.Message;

public class BeaconId : JavaObjectWrapper
{
	internal class Builder : JavaObjectWrapper
	{

		public Builder(AndroidJavaObject javaObject) { }

		public Builder() { }

		public BeaconId Build() { }

		public Builder SetHexId(string hexId) { }

		public Builder SetHexInstance(string hexInstance) { }

		public Builder SetHexNamespace(string hexNamespace) { }

		public Builder SetIBeaconUuid(AndroidJavaObject IBeaconUuid) { }

		public Builder SetMajor(short major) { }

		public Builder SetMinor(short minor) { }

	}

	private static readonly AndroidJavaClass androidJavaClass; //Field offset: 0x0

	public static int BEACON_TYPE_EDDYSTONE_UID
	{
		 get { } //Length: 130
	}

	public static int BEACON_TYPE_IBEACON
	{
		 get { } //Length: 130
	}

	public string BeaconUuid
	{
		 get { } //Length: 177
	}

	public static int EDDYSTONE_INSTANCE_LENGTH
	{
		 get { } //Length: 130
	}

	public static int EDDYSTONE_NAMESPACE_LENGTH
	{
		 get { } //Length: 130
	}

	public static int EDDYSTONE_UID_LENGTH
	{
		 get { } //Length: 130
	}

	public string Hex
	{
		 get { } //Length: 103
	}

	public static int IBEACON_ID_LENGTH
	{
		 get { } //Length: 130
	}

	public string Instance
	{
		 get { } //Length: 103
	}

	public int Length
	{
		 get { } //Length: 103
	}

	public short Major
	{
		 get { } //Length: 103
	}

	public short Minor
	{
		 get { } //Length: 103
	}

	public string NameSpace
	{
		 get { } //Length: 103
	}

	public string ToStringBeacon
	{
		 get { } //Length: 103
	}

	public int Type
	{
		 get { } //Length: 103
	}

	private static BeaconId() { }

	public BeaconId(AndroidJavaObject javaObject) { }

	public static int get_BEACON_TYPE_EDDYSTONE_UID() { }

	public static int get_BEACON_TYPE_IBEACON() { }

	public string get_BeaconUuid() { }

	public static int get_EDDYSTONE_INSTANCE_LENGTH() { }

	public static int get_EDDYSTONE_NAMESPACE_LENGTH() { }

	public static int get_EDDYSTONE_UID_LENGTH() { }

	public string get_Hex() { }

	public static int get_IBEACON_ID_LENGTH() { }

	public string get_Instance() { }

	public int get_Length() { }

	public short get_Major() { }

	public short get_Minor() { }

	public string get_NameSpace() { }

	public string get_ToStringBeacon() { }

	public int get_Type() { }

	public static BeaconId Parse(Message messsage) { }

}
