namespace HuaweiMobileServices.Game;

public sealed class ScoreSubmissionInfo : JavaObjectWrapper
{

	public string PlayerId
	{
		 get { } //Length: 87
	}

	public string RankingId
	{
		 get { } //Length: 87
	}

	public ScoreSubmissionInfo(AndroidJavaObject javaObject) { }

	public string get_PlayerId() { }

	public string get_RankingId() { }

	public Result GetSubmissionScoreResult(int paramInt) { }

}
