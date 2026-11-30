namespace HuaweiMobileServices.Game;

public class Ranking : JavaObjectWrapper
{
	public const int SCORE_VALUE_HIGH_BETTER; //Field offset: 0x0
	public const int SCORE_VALUE_SMALL_BETTER; //Field offset: 0x0

	public override string RankingDisplayName
	{
		 get { } //Length: 87
	}

	public override string RankingId
	{
		 get { } //Length: 87
	}

	public override string RankingImageUri
	{
		 get { } //Length: 87
	}

	public override int RankingScoreOrder
	{
		 get { } //Length: 103
	}

	public override IList<RankingVariant> RankingVariants
	{
		 get { } //Length: 166
	}

	public Ranking(AndroidJavaObject javaObject) { }

	public override string get_RankingDisplayName() { }

	public override string get_RankingId() { }

	public override string get_RankingImageUri() { }

	public override int get_RankingScoreOrder() { }

	public override IList<RankingVariant> get_RankingVariants() { }

}
