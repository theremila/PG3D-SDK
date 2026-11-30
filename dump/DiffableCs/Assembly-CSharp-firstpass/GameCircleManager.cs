//Type is in global namespace

public class GameCircleManager : MonoBehaviour
{

	public GameCircleManager() { }

	private void Awake() { }

	public void batchFriendsRequestComplete(string json) { }

	public void localPlayerFriendRequestComplete(string json) { }

	public void onAlreadySynchronized(string empty) { }

	public void OnApplicationFocus(bool focusStatus) { }

	public void OnAppplicationQuit() { }

	public void onDataUploadedToCloud(string empty) { }

	public void onDiskWriteComplete(string empty) { }

	public void onFirstSynchronize(string empty) { }

	public void onNewCloudData(string empty) { }

	public void onSignedInStateChange(string isSignedIn) { }

	public void onSyncFailed(string failReason) { }

	public void onThrottled(string empty) { }

	public void playerFailed(string json) { }

	public void playerReceived(string json) { }

	public void requestAchievementsFailed(string json) { }

	public void requestAchievementsForPlayerCompleted(string json) { }

	public void requestAchievementsSucceeded(string json) { }

	public void requestLeaderboardsFailed(string json) { }

	public void requestLeaderboardsSucceeded(string json) { }

	public void requestLocalPlayerScoreFailed(string json) { }

	public void requestLocalPlayerScoreSucceeded(string json) { }

	public void requestPercentileRanksFailed(string json) { }

	public void requestPercentileRanksForPlayerSucceeded(string json) { }

	public void requestPercentileRanksSucceeded(string json) { }

	public void requestPlayerScoreCompleted(string json) { }

	public void requestScoresFailed(string json) { }

	public void requestScoresSucceeded(string json) { }

	public void serviceNotReady(string param) { }

	public void serviceReady(string empty) { }

	public void submitScoreFailed(string json) { }

	public void submitScoreSucceeded(string json) { }

	public void updateAchievementFailed(string json) { }

	public void updateAchievementSucceeded(string json) { }

}
