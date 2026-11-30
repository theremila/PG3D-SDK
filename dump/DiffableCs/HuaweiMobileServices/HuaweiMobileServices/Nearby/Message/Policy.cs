namespace HuaweiMobileServices.Nearby.Message;

public class Policy : JavaObjectWrapper
{
	private static AndroidJavaClass androidJavaClass; //Field offset: 0x0

	public static Policy BLE_ONLY
	{
		 get { } //Length: 117
	}

	public static Policy DEFAULT
	{
		 get { } //Length: 117
	}

	public static int POLICY_DISTANCE_TYPE_DEFAULT
	{
		 get { } //Length: 130
	}

	public static int POLICY_DISTANCE_TYPE_EARSHOT
	{
		 get { } //Length: 130
	}

	public static int POLICY_FINDING_MODE_BROADCAST
	{
		 get { } //Length: 130
	}

	public static int POLICY_FINDING_MODE_DEFAULT
	{
		 get { } //Length: 130
	}

	public static int POLICY_FINDING_MODE_SCAN
	{
		 get { } //Length: 130
	}

	public static int POLICY_TTL_SECONDS_DEFAULT
	{
		 get { } //Length: 130
	}

	public static int POLICY_TTL_SECONDS_INFINITE
	{
		 get { } //Length: 130
	}

	public static int POLICY_TTL_SECONDS_MAX
	{
		 get { } //Length: 130
	}

	private static Policy() { }

	public Policy(AndroidJavaObject javaObject) { }

	public static Policy get_BLE_ONLY() { }

	public static Policy get_DEFAULT() { }

	public static int get_POLICY_DISTANCE_TYPE_DEFAULT() { }

	public static int get_POLICY_DISTANCE_TYPE_EARSHOT() { }

	public static int get_POLICY_FINDING_MODE_BROADCAST() { }

	public static int get_POLICY_FINDING_MODE_DEFAULT() { }

	public static int get_POLICY_FINDING_MODE_SCAN() { }

	public static int get_POLICY_TTL_SECONDS_DEFAULT() { }

	public static int get_POLICY_TTL_SECONDS_INFINITE() { }

	public static int get_POLICY_TTL_SECONDS_MAX() { }

}
