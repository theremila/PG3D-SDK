//Type is in global namespace

[Obfuscation(Exclude = True)]
public class AGSAchievementsClient : MonoBehaviour
{
	[CompilerGenerated]
	private static Action<AGSUpdateAchievementResponse> UpdateAchievementCompleted; //Field offset: 0x0
	[CompilerGenerated]
	private static Action<AGSRequestAchievementsResponse> RequestAchievementsCompleted; //Field offset: 0x8
	[CompilerGenerated]
	private static Action<AGSRequestAchievementsForPlayerResponse> RequestAchievementsForPlayerCompleted; //Field offset: 0x10
	[CompilerGenerated]
	private static Action<String, String> UpdateAchievementFailedEvent; //Field offset: 0x18
	[CompilerGenerated]
	private static Action<String> UpdateAchievementSucceededEvent; //Field offset: 0x20
	[CompilerGenerated]
	private static Action<List`1<AGSAchievement>> RequestAchievementsSucceededEvent; //Field offset: 0x28
	[CompilerGenerated]
	private static Action<String> RequestAchievementsFailedEvent; //Field offset: 0x30

	public static event Action<AGSRequestAchievementsResponse> RequestAchievementsCompleted
	{
		[CompilerGenerated]
		 add { } //Length: 261
		[CompilerGenerated]
		 remove { } //Length: 261
	}

	[Obsolete("RequestAchievementsFailedEvent is deprecated. Use RequestAchievementsCompleted instead.")]
	public static event Action<String> RequestAchievementsFailedEvent
	{
		[CompilerGenerated]
		 add { } //Length: 261
		[CompilerGenerated]
		 remove { } //Length: 261
	}

	public static event Action<AGSRequestAchievementsForPlayerResponse> RequestAchievementsForPlayerCompleted
	{
		[CompilerGenerated]
		 add { } //Length: 261
		[CompilerGenerated]
		 remove { } //Length: 261
	}

	[Obsolete("RequestAchievementsSucceededEvent is deprecated. Use RequestAchievementsCompleted instead.")]
	public static event Action<List`1<AGSAchievement>> RequestAchievementsSucceededEvent
	{
		[CompilerGenerated]
		 add { } //Length: 261
		[CompilerGenerated]
		 remove { } //Length: 261
	}

	public static event Action<AGSUpdateAchievementResponse> UpdateAchievementCompleted
	{
		[CompilerGenerated]
		 add { } //Length: 257
		[CompilerGenerated]
		 remove { } //Length: 257
	}

	[Obsolete("UpdateAchievementFailedEvent is deprecated. Use UpdateAchievementCompleted instead.")]
	public static event Action<String, String> UpdateAchievementFailedEvent
	{
		[CompilerGenerated]
		 add { } //Length: 261
		[CompilerGenerated]
		 remove { } //Length: 261
	}

	[Obsolete("UpdateAchievementSucceededEvent is deprecated. Use UpdateAchievementCompleted instead.")]
	public static event Action<String> UpdateAchievementSucceededEvent
	{
		[CompilerGenerated]
		 add { } //Length: 261
		[CompilerGenerated]
		 remove { } //Length: 261
	}

	private static AGSAchievementsClient() { }

	public AGSAchievementsClient() { }

	[CompilerGenerated]
	public static void add_RequestAchievementsCompleted(Action<AGSRequestAchievementsResponse> value) { }

	[CompilerGenerated]
	public static void add_RequestAchievementsFailedEvent(Action<String> value) { }

	[CompilerGenerated]
	public static void add_RequestAchievementsForPlayerCompleted(Action<AGSRequestAchievementsForPlayerResponse> value) { }

	[CompilerGenerated]
	public static void add_RequestAchievementsSucceededEvent(Action<List`1<AGSAchievement>> value) { }

	[CompilerGenerated]
	public static void add_UpdateAchievementCompleted(Action<AGSUpdateAchievementResponse> value) { }

	[CompilerGenerated]
	public static void add_UpdateAchievementFailedEvent(Action<String, String> value) { }

	[CompilerGenerated]
	public static void add_UpdateAchievementSucceededEvent(Action<String> value) { }

	[CompilerGenerated]
	public static void remove_RequestAchievementsCompleted(Action<AGSRequestAchievementsResponse> value) { }

	[CompilerGenerated]
	public static void remove_RequestAchievementsFailedEvent(Action<String> value) { }

	[CompilerGenerated]
	public static void remove_RequestAchievementsForPlayerCompleted(Action<AGSRequestAchievementsForPlayerResponse> value) { }

	[CompilerGenerated]
	public static void remove_RequestAchievementsSucceededEvent(Action<List`1<AGSAchievement>> value) { }

	[CompilerGenerated]
	public static void remove_UpdateAchievementCompleted(Action<AGSUpdateAchievementResponse> value) { }

	[CompilerGenerated]
	public static void remove_UpdateAchievementFailedEvent(Action<String, String> value) { }

	[CompilerGenerated]
	public static void remove_UpdateAchievementSucceededEvent(Action<String> value) { }

	public static void RequestAchievements(int userData = 0) { }

	public static void RequestAchievementsFailed(string json) { }

	public static void RequestAchievementsForPlayer(string playerId, int userData = 0) { }

	public static void RequestAchievementsForPlayerComplete(string json) { }

	public static void RequestAchievementsSucceeded(string json) { }

	public static void ShowAchievementsOverlay() { }

	public static void UpdateAchievementFailed(string json) { }

	public static void UpdateAchievementProgress(string achievementId, float progress, int userData = 0) { }

	public static void UpdateAchievementSucceeded(string json) { }

}
