namespace UnityEngine.SocialPlatforms;

[Obsolete("Local is deprecated and will be removed in a future release.", False)]
public class Local : ISocialPlatform
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Comparison<Score> <>9__20_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal int <SortScores>b__20_0(Score s1, Score s2) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass10_0
	{
		public Action<Boolean, String> callback; //Field offset: 0x10

		public <>c__DisplayClass10_0() { }

		internal void <UnityEngine.SocialPlatforms.ISocialPlatform.Authenticate>b__0(bool success) { }

	}

	private static LocalUser m_LocalUser; //Field offset: 0x0
	private List<UserProfile> m_Friends; //Field offset: 0x10
	private List<UserProfile> m_Users; //Field offset: 0x18
	private List<AchievementDescription> m_AchievementDescriptions; //Field offset: 0x20
	private List<Achievement> m_Achievements; //Field offset: 0x28
	private List<Leaderboard> m_Leaderboards; //Field offset: 0x30
	private Texture2D m_DefaultTexture; //Field offset: 0x38

	public override ILocalUser localUser
	{
		 get { } //Length: 432
	}

	public Local() { }

	private Texture2D CreateDummyTexture(int width, int height) { }

	public override ILocalUser get_localUser() { }

	private void PopulateStaticData() { }

	public override void ReportProgress(string id, double progress, Action<Boolean> callback) { }

	public override void ReportScore(long score, string board, Action<Boolean> callback) { }

	private void SetLocalPlayerScore(Leaderboard board) { }

	public override void ShowAchievementsUI() { }

	public override void ShowLeaderboardUI() { }

	private void SortScores(Leaderboard board) { }

	private override void UnityEngine.SocialPlatforms.ISocialPlatform.Authenticate(ILocalUser user, Action<Boolean> callback) { }

	private override void UnityEngine.SocialPlatforms.ISocialPlatform.Authenticate(ILocalUser user, Action<Boolean, String> callback) { }

	private override bool UnityEngine.SocialPlatforms.ISocialPlatform.GetLoading(ILeaderboard board) { }

	private override void UnityEngine.SocialPlatforms.ISocialPlatform.LoadFriends(ILocalUser user, Action<Boolean> callback) { }

	private override void UnityEngine.SocialPlatforms.ISocialPlatform.LoadScores(ILeaderboard board, Action<Boolean> callback) { }

	private bool VerifyUser() { }

}
