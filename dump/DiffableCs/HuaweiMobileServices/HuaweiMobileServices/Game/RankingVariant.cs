namespace HuaweiMobileServices.Game;

public class RankingVariant : JavaObjectWrapper
{
	public const int NUM_SCORES_UNKNOWN; //Field offset: 0x0
	public const int PLAYER_RANK_UNKNOWN; //Field offset: 0x0
	public const int PLAYER_SCORE_UNKNOWN; //Field offset: 0x0
	public const int NUM_TIME_DIMENSION; //Field offset: 0x0
	public const int TIME_DIMENSION_DAILY; //Field offset: 0x0
	public const int TIME_DIMENSION_WEEKLY; //Field offset: 0x0
	public const int TIME_DIMENSION_ALL_TIME; //Field offset: 0x0

	public string DisplayRanking
	{
		 get { } //Length: 87
	}

	public string PlayerDisplayScore
	{
		 get { } //Length: 87
	}

	public long PlayerRank
	{
		 get { } //Length: 103
	}

	public long PlayerRawScore
	{
		 get { } //Length: 103
	}

	public string PlayerScoreTips
	{
		 get { } //Length: 87
	}

	public long RankTotalScoreNum
	{
		 get { } //Length: 103
	}

	public RankingVariant(AndroidJavaObject javaObject) { }

	public string get_DisplayRanking() { }

	public string get_PlayerDisplayScore() { }

	public long get_PlayerRank() { }

	public long get_PlayerRawScore() { }

	public string get_PlayerScoreTips() { }

	public long get_RankTotalScoreNum() { }

	public bool HasPlayerInfo() { }

	public int TimeDimension() { }

}
