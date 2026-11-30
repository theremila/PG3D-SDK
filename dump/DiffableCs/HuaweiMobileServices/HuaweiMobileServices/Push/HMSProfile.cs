namespace HuaweiMobileServices.Push;

public class HMSProfile : JavaObjectWrapper
{
	private static AndroidJavaClass androidJavaClass; //Field offset: 0x0

	public static int CUSTOM_PROFILE
	{
		 get { } //Length: 130
	}

	public static int HUAWEI_PROFILE
	{
		 get { } //Length: 130
	}

	public bool SupportProfile
	{
		 get { } //Length: 103
	}

	public static int UNDEFINED_PROFILE
	{
		 get { } //Length: 130
	}

	private static HMSProfile() { }

	public HMSProfile(AndroidJavaObject javaObject) { }

	public bool AddProfile(int type, string profileId) { }

	public bool AddProfile(string subjectId, int type, string profileId) { }

	public bool DeleteProfile(string profileId) { }

	public bool DeleteProfile(string subjectId, string profileId) { }

	public static int get_CUSTOM_PROFILE() { }

	public static int get_HUAWEI_PROFILE() { }

	public bool get_SupportProfile() { }

	public static int get_UNDEFINED_PROFILE() { }

	public static HMSProfile GetInstance() { }

}
