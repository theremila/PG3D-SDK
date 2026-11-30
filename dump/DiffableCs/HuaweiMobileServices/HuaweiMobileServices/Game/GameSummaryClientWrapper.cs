namespace HuaweiMobileServices.Game;

internal class GameSummaryClientWrapper : JavaObjectWrapper, IGameSummaryClient
{

	public override ITask<GameSummary> GameSummary
	{
		 get { } //Length: 103
	}

	public override ITask<GameSummary> LocalGameSummary
	{
		 get { } //Length: 103
	}

	public GameSummaryClientWrapper(AndroidJavaObject javaObject) { }

	public override ITask<GameSummary> get_GameSummary() { }

	public override ITask<GameSummary> get_LocalGameSummary() { }

}
