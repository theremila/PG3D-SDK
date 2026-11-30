namespace HuaweiMobileServices.Game;

public interface IGameSummaryClient
{

	public ITask<GameSummary> GameSummary
	{
		 get { } //Length: 0
	}

	public ITask<GameSummary> LocalGameSummary
	{
		 get { } //Length: 0
	}

	public ITask<GameSummary> get_GameSummary() { }

	public ITask<GameSummary> get_LocalGameSummary() { }

}
