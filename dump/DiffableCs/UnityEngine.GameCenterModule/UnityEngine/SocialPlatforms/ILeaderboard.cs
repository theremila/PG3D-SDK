namespace UnityEngine.SocialPlatforms;

[Obsolete("ILeaderboard is deprecated and will be removed in a future release.", False)]
public interface ILeaderboard
{

	public bool loading
	{
		 get { } //Length: 0
	}

	public bool get_loading() { }

	public void LoadScores(Action<Boolean> callback) { }

}
