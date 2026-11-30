namespace Holoville.HOTween;

public class Sequence : ABSTweenComponent
{
	private class HOTSeqItem
	{
		public readonly SeqItemType seqItemType; //Field offset: 0x10
		public readonly TweenCallback callback; //Field offset: 0x18
		public readonly TweenCallbackWParms callbackWParms; //Field offset: 0x20
		public readonly Object[] callbackParms; //Field offset: 0x28
		public float startTime; //Field offset: 0x30
		private readonly float _duration; //Field offset: 0x34
		public readonly ABSTweenComponent twMember; //Field offset: 0x38

		public float duration
		{
			 get { } //Length: 26
		}

		public HOTSeqItem(float p_startTime, ABSTweenComponent p_twMember) { }

		public HOTSeqItem(float p_startTime, float p_duration) { }

		public float get_duration() { }

	}

	private enum SeqItemType : int
	{
		Interval = 0,
		Tween = 1,
		Callback = 2,
	}

	private bool hasCallbacks; //Field offset: 0x168
	private int prevIncrementalCompletedLoops; //Field offset: 0x16C
	private float prevElapsed; //Field offset: 0x170
	private List<HOTSeqItem> items; //Field offset: 0x178

	internal virtual bool steadyIgnoreCallbacks
	{
		internal get { } //Length: 5
		internal set { } //Length: 193
	}

	public Sequence() { }

	public Sequence(SequenceParms p_parms) { }

	public float Append(IHOTweenComponent p_twMember) { }

	private float Append(IHOTweenComponent p_twMember, float p_duration) { }

	private static void CheckSpeedBasedTween(IHOTweenComponent p_twMember) { }

	internal virtual void Complete(bool p_autoRemoveFromHOTween) { }

	internal virtual void FillPluginsList(List<ABSTweenPlugin> p_plugs) { }

	internal virtual bool get_steadyIgnoreCallbacks() { }

	public List<Tweener> GetTweenersByTarget(object p_target) { }

	internal virtual List<IHOTweenComponent> GetTweensById(string p_id) { }

	internal virtual List<IHOTweenComponent> GetTweensByIntId(int p_intId) { }

	public virtual List<Object> GetTweenTargets() { }

	protected virtual bool GoTo(float p_time, bool p_play, bool p_forceUpdate, bool p_ignoreCallbacks) { }

	public float Insert(float p_time, IHOTweenComponent p_twMember) { }

	private float Insert(float p_time, IHOTweenComponent p_twMember, float p_duration) { }

	public virtual bool IsLinkedTo(object p_target) { }

	public virtual bool IsTweening(int p_id) { }

	public virtual bool IsTweening(string p_id) { }

	public virtual bool IsTweening(object p_target) { }

	internal virtual void Kill(bool p_autoRemoveFromHOTween) { }

	internal void Remove(ABSTweenComponent p_tween) { }

	public virtual void Restart() { }

	public virtual void Rewind() { }

	private void Rewind(bool p_play) { }

	internal virtual void set_steadyIgnoreCallbacks(bool value) { }

	internal virtual void SetIncremental(int p_diffIncr) { }

	protected virtual void Startup() { }

	private void TweenStartupIteration() { }

	internal virtual bool Update(float p_shortElapsed, bool p_forceUpdate, bool p_isStartupIteration, bool p_ignoreCallbacks) { }

}
