namespace HuaweiMobileServices.Location;

public class ActivityIdentificationData : JavaObjectWrapper
{
	private static readonly AndroidJavaClass javaClass; //Field offset: 0x0
	public static int VEHICLE; //Field offset: 0x8
	public static int BIKE; //Field offset: 0xC
	public static int FOOT; //Field offset: 0x10
	public static int STILL; //Field offset: 0x14
	public static int OTHERS; //Field offset: 0x18
	public static int WALKING; //Field offset: 0x1C
	public static int RUNNING; //Field offset: 0x20

	private static ActivityIdentificationData() { }

	public ActivityIdentificationData(AndroidJavaObject javaObject) { }

	public ActivityIdentificationData(int identificationActivity, int possibility) { }

	public int GetIdentificationActivity() { }

	public int GetPossibility() { }

	public static bool IsValidType(int type) { }

	public void SetIdentificationActivity(int identificationActivity) { }

	public void SetPossibility(int possibility) { }

}
