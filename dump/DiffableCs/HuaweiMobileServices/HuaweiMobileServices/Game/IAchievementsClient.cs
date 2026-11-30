namespace HuaweiMobileServices.Game;

public interface IAchievementsClient
{

	public ITask<IList`1<Achievement>> GetAchievementList(bool paramBoolean) { }

	public void Grow(string paramString, int paramInt) { }

	public ITask<Boolean> GrowWithResult(string paramString, int paramInt) { }

	public void MakeSteps(string paramString, int paramInt) { }

	public ITask<Boolean> MakeStepsWithResult(string paramString, int paramInt) { }

	public void Reach(string paramString) { }

	public ITask<Void> ReachWithResult(string paramString) { }

	public void ShowAchievementList(Action onSuccess, Action<HMSException> onFailure) { }

	public Task ShowAchievementListAsync() { }

	public void Visualize(string paramString) { }

	public ITask<Void> VisualizeWithResult(string paramString) { }

}
