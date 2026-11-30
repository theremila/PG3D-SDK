namespace HuaweiMobileServices.Game;

public class RankingScores : JavaObjectWrapper
{

	public Ranking Ranking
	{
		 get { } //Length: 103
	}

	public IList<RankingScore> RankingScore
	{
		 get { } //Length: 103
	}

	public RankingScores(AndroidJavaObject javaObject) { }

	public Ranking get_Ranking() { }

	public IList<RankingScore> get_RankingScore() { }

}
