namespace HuaweiMobileServices.Id;

public class HmsInstanceId : JavaObjectWrapper
{
	private static readonly AndroidJavaClass sJavaClass; //Field offset: 0x0

	public override ITask<AAIDResult> AAID
	{
		 get { } //Length: 103
	}

	public override long CreationTime
	{
		 get { } //Length: 103
	}

	public override string Id
	{
		 get { } //Length: 87
	}

	private static HmsInstanceId() { }

	public HmsInstanceId(AndroidJavaObject javaObject) { }

	public override void DeleteAAID() { }

	public override void DeleteToken(string paramString1, string paramString2) { }

	public override void DeleteToken(string subjectId) { }

	public override ITask<AAIDResult> get_AAID() { }

	public override long get_CreationTime() { }

	public override string get_Id() { }

	public static HmsInstanceId GetInstance() { }

	public override string GetToken(string paramString1, string paramString2) { }

}
