namespace HuaweiMobileServices.Game;

public class RankingScore : JavaObjectWrapper
{
	public const int RANK_UNKNOWN; //Field offset: 0x0

	public override string DisplayRank
	{
		 get { } //Length: 87
	}

	public override long PlayerRank
	{
		 get { } //Length: 103
	}

	public override long PlayerRawScore
	{
		 get { } //Length: 103
	}

	public override string RankingDisplayScore
	{
		 get { } //Length: 87
	}

	public override string ScoreOwnerDisplayName
	{
		 get { } //Length: 87
	}

	public override string ScoreOwnerHiIconUri
	{
		 get { } //Length: 87
	}

	public override string ScoreOwnerIconUri
	{
		 get { } //Length: 87
	}

	public override Player ScoreOwnerPlayer
	{
		 get { } //Length: 103
	}

	public override long ScoreTimestamp
	{
		 get { } //Length: 103
	}

	public override string ScoreTips
	{
		 get { } //Length: 87
	}

	public override int TimeDimension
	{
		 get { } //Length: 103
	}

	public RankingScore(AndroidJavaObject javaObject) { }

	public override string get_DisplayRank() { }

	public override long get_PlayerRank() { }

	public override long get_PlayerRawScore() { }

	public override string get_RankingDisplayScore() { }

	public override string get_ScoreOwnerDisplayName() { }

	public override string get_ScoreOwnerHiIconUri() { }

	public override string get_ScoreOwnerIconUri() { }

	public override Player get_ScoreOwnerPlayer() { }

	public override long get_ScoreTimestamp() { }

	public override string get_ScoreTips() { }

	public override int get_TimeDimension() { }

}
