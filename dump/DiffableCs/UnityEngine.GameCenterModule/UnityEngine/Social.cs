namespace UnityEngine;

[Obsolete("Social is deprecated and will be removed in a future release.", False)]
public static class Social
{

	public static ISocialPlatform Active
	{
		 get { } //Length: 9
	}

	public static ILocalUser localUser
	{
		 get { } //Length: 180
	}

	public static ISocialPlatform get_Active() { }

	public static ILocalUser get_localUser() { }

	public static void ReportProgress(string achievementID, double progress, Action<Boolean> callback) { }

	public static void ReportScore(long score, string board, Action<Boolean> callback) { }

	public static void ShowAchievementsUI() { }

	public static void ShowLeaderboardUI() { }

}
