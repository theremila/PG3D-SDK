namespace HuaweiMobileServices.Game;

public interface IPlayersClient
{

	public ITask<String> CachePlayerId
	{
		 get { } //Length: 0
	}

	public ITask<Player> CurrentPlayer
	{
		 get { } //Length: 0
	}

	public ITask<Player> GamePlayer
	{
		 get { } //Length: 0
	}

	public ITask<String> get_CachePlayerId() { }

	public ITask<Player> get_CurrentPlayer() { }

	public ITask<Player> get_GamePlayer() { }

	public ITask<Player> GetGamePlayer(bool isRequirePlayerId) { }

	public ITask<PlayerExtraInfo> GetPlayerExtraInfo(string paramString) { }

	public ITask<Void> SavePlayerInfo(AppPlayerInfo paramAppPlayerInfo) { }

	public void SetGameTrialProcess(Action onTrialTimeOut, Action<Boolean> onCheckRealNameResult) { }

	public ITask<String> SubmitPlayerEvent(string playerId, string eventId, string eventType) { }

	public ITask<String> SubmitPlayerEvent(string eventId, string eventType) { }

}
