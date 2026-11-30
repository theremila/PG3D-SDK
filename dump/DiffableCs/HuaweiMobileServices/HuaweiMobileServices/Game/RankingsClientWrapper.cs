namespace HuaweiMobileServices.Game;

internal class RankingsClientWrapper : JavaObjectWrapper, IRankingsClient
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass2_0
	{
		public Action<HMSException> onFailure; //Field offset: 0x10
		public RankingsClientWrapper <>4__this; //Field offset: 0x18
		public Action onSuccess; //Field offset: 0x20
		public Action <>9__3; //Field offset: 0x28
		public Action<AndroidIntent> <>9__2; //Field offset: 0x30

		public <>c__DisplayClass2_0() { }

		internal void <ShowTotalRankings>b__0(AndroidJavaObject intent) { }

		internal void <ShowTotalRankings>b__1(HMSException exception) { }

		internal void <ShowTotalRankings>b__2(AndroidIntent nothing) { }

		internal void <ShowTotalRankings>b__3() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass2_1
	{
		public HMSException exception; //Field offset: 0x10
		public <>c__DisplayClass2_0 CS$<>8__locals1; //Field offset: 0x18

		public <>c__DisplayClass2_1() { }

		internal void <ShowTotalRankings>b__4() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass3_0
	{
		public TaskCompletionSource<Int32> task; //Field offset: 0x10

		public <>c__DisplayClass3_0() { }

		internal void <ShowTotalRankingsAsync>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass8_0
	{
		public Action<HMSException> onFailure; //Field offset: 0x10
		public RankingsClientWrapper <>4__this; //Field offset: 0x18
		public Action onSuccess; //Field offset: 0x20
		public Action <>9__3; //Field offset: 0x28
		public Action<AndroidIntent> <>9__2; //Field offset: 0x30

		public <>c__DisplayClass8_0() { }

		internal void <GetRankingIntent>b__0(AndroidJavaObject intent) { }

		internal void <GetRankingIntent>b__1(HMSException exception) { }

		internal void <GetRankingIntent>b__2(AndroidIntent returnedIntent) { }

		internal void <GetRankingIntent>b__3() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass8_1
	{
		public HMSException exception; //Field offset: 0x10
		public <>c__DisplayClass8_0 CS$<>8__locals1; //Field offset: 0x18

		public <>c__DisplayClass8_1() { }

		internal void <GetRankingIntent>b__4() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass9_0
	{
		public Action<HMSException> onFailure; //Field offset: 0x10
		public RankingsClientWrapper <>4__this; //Field offset: 0x18
		public Action onSuccess; //Field offset: 0x20
		public Action <>9__3; //Field offset: 0x28
		public Action<AndroidIntent> <>9__2; //Field offset: 0x30

		public <>c__DisplayClass9_0() { }

		internal void <GetRankingIntent>b__0(AndroidJavaObject intent) { }

		internal void <GetRankingIntent>b__1(HMSException exception) { }

		internal void <GetRankingIntent>b__2(AndroidIntent returnedIntent) { }

		internal void <GetRankingIntent>b__3() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass9_1
	{
		public HMSException exception; //Field offset: 0x10
		public <>c__DisplayClass9_0 CS$<>8__locals1; //Field offset: 0x18

		public <>c__DisplayClass9_1() { }

		internal void <GetRankingIntent>b__4() { }

	}

	private static readonly AndroidJavaClass sJavaClass; //Field offset: 0x0

	private static RankingsClientWrapper() { }

	public RankingsClientWrapper(AndroidJavaObject javaObject) { }

	public override ITask<RankingScore> GetCurrentPlayerRankingScore(string paramString, int paramInt) { }

	public override ITask<RankingScores> GetMoreRankingScores(string paramString, long paramLong, int paramInt1, int paramInt2, int paramInt3) { }

	public override ITask<RankingScores> GetPlayerCenteredRankingScores(string paramString, int paramInt1, int paramInt2, bool paramBoolean) { }

	public override ITask<RankingScores> GetPlayerCenteredRankingScores(string paramString, int paramInt1, int paramInt2, long paramLong, int paramInt3) { }

	public override void GetRankingIntent(string rankingId, Action onSuccess, Action<HMSException> onFailure) { }

	public override void GetRankingIntent(string rankingId, int timeDimension, Action onSuccess, Action<HMSException> onFailure) { }

	public override ITask<Ranking> GetRankingSummary(string paramString, bool paramBoolean) { }

	public override ITask<IList`1<Ranking>> GetRankingSummary(bool paramBoolean) { }

	public override ITask<Int32> GetRankingSwitchStatus() { }

	public override ITask<RankingScores> GetRankingTopScores(string paramString, int paramInt1, int paramInt2, long paramLong, int paramInt3) { }

	public override ITask<RankingScores> GetRankingTopScores(string paramString, int paramInt1, int paramInt2, bool paramBoolean) { }

	public override ITask<Int32> SetRankingSwitchStatus(int paramInt) { }

	public override void ShowTotalRankings(Action onSuccess, Action<HMSException> onFailure) { }

	public override Task ShowTotalRankingsAsync() { }

	public override void SubmitRankingScore(string rankingId, long score, string scoreTips) { }

	public override void SubmitRankingScore(string rankingId, long score) { }

	public override ITask<ScoreSubmissionInfo> SubmitScoreWithResult(string paramString1, long paramLong, string paramString2) { }

	public override ITask<ScoreSubmissionInfo> SubmitScoreWithResult(string paramString, long paramLong) { }

}
