//Type is in global namespace

public class GameCircleSocial : ISocialPlatform
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass25_0
	{
		public Action<Boolean, String> callback; //Field offset: 0x10

		public <>c__DisplayClass25_0() { }

		internal void <Authenticate>b__0(bool success) { }

	}

	private static GameCircleSocial socialInstance; //Field offset: 0x0
	private AGSSocialLocalUser gameCircleLocalUser; //Field offset: 0x10
	private int requestID; //Field offset: 0x18
	private Action<Boolean> authenticationCallback; //Field offset: 0x20
	private Dictionary<Int32, Action`1<Boolean>> simpleCallbacks; //Field offset: 0x28
	private Dictionary<Int32, Action`1<IAchievementDescription[]>> loadAchievementDescriptionsCallbacks; //Field offset: 0x30
	private Dictionary<Int32, Action`1<IAchievement[]>> loadAchievementsCallbacks; //Field offset: 0x38
	private Dictionary<Int32, AGSSocialLeaderboard> leaderboardForRequest; //Field offset: 0x40
	private Dictionary<Int32, Action`1<IScore[]>> loadScoresCallbacks; //Field offset: 0x48

	public static GameCircleSocial Instance
	{
		 get { } //Length: 78
	}

	public override ILocalUser localUser
	{
		 get { } //Length: 5
	}

	private static GameCircleSocial() { }

	private GameCircleSocial() { }

	public override void Authenticate(ILocalUser user, Action<Boolean, String> callback) { }

	public override void Authenticate(ILocalUser user, Action<Boolean> callback) { }

	public override IAchievement CreateAchievement() { }

	public override ILeaderboard CreateLeaderboard() { }

	private LeaderboardScope fromTimeScope(TimeScope scope) { }

	public static GameCircleSocial get_Instance() { }

	public override ILocalUser get_localUser() { }

	public override bool GetLoading(ILeaderboard board) { }

	public override void LoadAchievementDescriptions(Action<IAchievementDescription[]> callback) { }

	public override void LoadAchievements(Action<IAchievement[]> callback) { }

	public override void LoadFriends(ILocalUser user, Action<Boolean> callback) { }

	public override void LoadScores(ILeaderboard board, Action<Boolean> callback) { }

	public override void LoadScores(string leaderboardID, Action<IScore[]> callback) { }

	public override void LoadUsers(String[] userIDs, Action<IUserProfile[]> callback) { }

	private void OnRequestAchievementsCompleted(AGSRequestAchievementsResponse response) { }

	private void OnRequestBatchFriendsCompleted(AGSRequestBatchFriendsResponse response) { }

	private void OnRequestFriendIdsCompleted(AGSRequestFriendIdsResponse response) { }

	private void OnRequestLocalPlayerScoreCompleted(AGSRequestScoreResponse response) { }

	private void OnRequestPlayerCompleted(AGSRequestPlayerResponse response) { }

	private void OnRequestScoresCompleted(AGSRequestScoresResponse response) { }

	private void OnServiceNotReady(string error) { }

	private void OnServiceReady() { }

	private void OnSubmitScoreCompleted(AGSSubmitScoreResponse response) { }

	private void OnUpdateAchievementCompleted(AGSUpdateAchievementResponse response) { }

	public override void ReportProgress(string achievementID, double progress, Action<Boolean> callback) { }

	public override void ReportScore(long score, string board, Action<Boolean> callback) { }

	public void RequestFriends(Action<Boolean> callback) { }

	public void RequestLocalPlayer(Action<Boolean> callback) { }

	public void RequestLocalUserScore(AGSSocialLeaderboard leaderboard) { }

	public void RequestScores(AGSSocialLeaderboard leaderboard, Action<Boolean> callback) { }

	public override void ShowAchievementsUI() { }

	public override void ShowLeaderboardUI() { }

}
