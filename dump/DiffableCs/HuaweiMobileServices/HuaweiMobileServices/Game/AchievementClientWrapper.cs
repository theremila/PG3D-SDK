namespace HuaweiMobileServices.Game;

internal class AchievementClientWrapper : JavaObjectWrapper, IAchievementsClient
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass2_0
	{
		public TaskCompletionSource<Int32> task; //Field offset: 0x10

		public <>c__DisplayClass2_0() { }

		internal void <ShowAchievementListAsync>b__0() { }

	}


	public AchievementClientWrapper(AndroidJavaObject javaObject) { }

	public override ITask<IList`1<Achievement>> GetAchievementList(bool paramBoolean) { }

	public override void Grow(string paramString, int paramInt) { }

	public override ITask<Boolean> GrowWithResult(string paramString, int paramInt) { }

	public override void MakeSteps(string paramString, int paramInt) { }

	public override ITask<Boolean> MakeStepsWithResult(string paramString, int paramInt) { }

	public override void Reach(string paramString) { }

	public override ITask<Void> ReachWithResult(string paramString) { }

	public override void ShowAchievementList(Action onSuccess, Action<HMSException> onFailure) { }

	public override Task ShowAchievementListAsync() { }

	public override void Visualize(string paramString) { }

	public override ITask<Void> VisualizeWithResult(string paramString) { }

}
