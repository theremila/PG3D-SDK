namespace HuaweiMobileServices.Game;

public interface IRankingsClient
{

	public ITask<RankingScore> GetCurrentPlayerRankingScore(string paramString, int paramInt) { }

	public ITask<RankingScores> GetMoreRankingScores(string paramString, long paramLong, int paramInt1, int paramInt2, int paramInt3) { }

	public ITask<RankingScores> GetPlayerCenteredRankingScores(string paramString, int paramInt1, int paramInt2, long paramLong, int paramInt3) { }

	public ITask<RankingScores> GetPlayerCenteredRankingScores(string paramString, int paramInt1, int paramInt2, bool paramBoolean) { }

	public void GetRankingIntent(string rankingId, int timeDimention, Action onSuccess, Action<HMSException> onFailure) { }

	public void GetRankingIntent(string rankingId, Action onSuccess, Action<HMSException> onFailure) { }

	public ITask<Ranking> GetRankingSummary(string paramString, bool paramBoolean) { }

	public ITask<IList`1<Ranking>> GetRankingSummary(bool paramBoolean) { }

	public ITask<Int32> GetRankingSwitchStatus() { }

	public ITask<RankingScores> GetRankingTopScores(string paramString, int paramInt1, int paramInt2, long paramLong, int paramInt3) { }

	public ITask<RankingScores> GetRankingTopScores(string paramString, int paramInt1, int paramInt2, bool paramBoolean) { }

	public ITask<Int32> SetRankingSwitchStatus(int paramInt) { }

	public void ShowTotalRankings(Action onSuccess, Action<HMSException> onFailure) { }

	public Task ShowTotalRankingsAsync() { }

	public void SubmitRankingScore(string paramString, long paramLong) { }

	public void SubmitRankingScore(string paramString1, long paramLong, string paramString2) { }

	public ITask<ScoreSubmissionInfo> SubmitScoreWithResult(string paramString, long paramLong) { }

	public ITask<ScoreSubmissionInfo> SubmitScoreWithResult(string paramString1, long paramLong, string paramString2) { }

}
