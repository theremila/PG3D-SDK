namespace HuaweiMobileServices.Game;

internal class PlayersClientWrapper : JavaObjectWrapper, IPlayersClient
{

	public override ITask<String> CachePlayerId
	{
		 get { } //Length: 103
	}

	public override ITask<Player> CurrentPlayer
	{
		 get { } //Length: 103
	}

	public override ITask<Player> GamePlayer
	{
		 get { } //Length: 103
	}

	public PlayersClientWrapper(AndroidJavaObject javaObject) { }

	public override ITask<String> get_CachePlayerId() { }

	public override ITask<Player> get_CurrentPlayer() { }

	public override ITask<Player> get_GamePlayer() { }

	public override ITask<Player> GetGamePlayer(bool isRequirePlayerId) { }

	public override ITask<PlayerExtraInfo> GetPlayerExtraInfo(string transactionId) { }

	public override ITask<Void> SavePlayerInfo(AppPlayerInfo paramAppPlayerInfo) { }

	public override void SetGameTrialProcess(Action onTrialTimeOut, Action<Boolean> onCheckRealNameResult) { }

	public override ITask<String> SubmitPlayerEvent(string playerId, string eventId, string eventType) { }

	public override ITask<String> SubmitPlayerEvent(string eventId, string eventType) { }

}
