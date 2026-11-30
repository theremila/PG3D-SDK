namespace Holoville.HOTween;

public class HOTween : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <StartCoroutines_StartTimeScaleIndependentUpdate>d__3 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private object <>2__current; //Field offset: 0x10
		private int <>1__state; //Field offset: 0x18
		public HOTween <>4__this; //Field offset: 0x20

		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		[DebuggerHidden]
		public <StartCoroutines_StartTimeScaleIndependentUpdate>d__3(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class <TimeScaleIndependentUpdate>d__0 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private object <>2__current; //Field offset: 0x10
		private int <>1__state; //Field offset: 0x18
		public float <elapsed>5__1; //Field offset: 0x1C

		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		[DebuggerHidden]
		public <TimeScaleIndependentUpdate>d__0(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		private override void System.IDisposable.Dispose() { }

	}

	public const string VERSION; //Field offset: 0x0
	public const string AUTHOR; //Field offset: 0x0
	private const string GAMEOBJNAME; //Field offset: 0x0
	public static UpdateType defUpdateType; //Field offset: 0x0
	public static float defTimeScale; //Field offset: 0x4
	public static EaseType defEaseType; //Field offset: 0x8
	public static float defEaseOvershootOrAmplitude; //Field offset: 0xC
	public static float defEasePeriod; //Field offset: 0x10
	public static LoopType defLoopType; //Field offset: 0x14
	public static bool showPathGizmos; //Field offset: 0x18
	public static WarningLevel warningLevel; //Field offset: 0x1C
	internal static bool isIOS; //Field offset: 0x20
	internal static bool isEditor; //Field offset: 0x21
	internal static List<ABSTweenComponent> onCompletes; //Field offset: 0x28
	private static bool initialized; //Field offset: 0x30
	private static bool isPermanent; //Field offset: 0x31
	private static bool renameInstToCountTw; //Field offset: 0x32
	private static float time; //Field offset: 0x34
	private static bool isQuitting; //Field offset: 0x38
	private static List<Int32> tweensToRemoveIndexes; //Field offset: 0x40
	internal static OverwriteManager overwriteManager; //Field offset: 0x48
	private static List<ABSTweenComponent> tweens; //Field offset: 0x50
	private static GameObject tweenGOInstance; //Field offset: 0x58
	private static HOTween it; //Field offset: 0x60
	[CompilerGenerated]
	private static bool <isUpdateLoop>k__BackingField; //Field offset: 0x68

	internal static bool isUpdateLoop
	{
		[CompilerGenerated]
		internal get { } //Length: 79
		[CompilerGenerated]
		private set { } //Length: 84
	}

	public static int totTweens
	{
		 get { } //Length: 143
	}

	private static HOTween() { }

	public HOTween() { }

	internal static void AddSequence(Sequence p_sequence) { }

	private static void AddTween(ABSTweenComponent p_tween) { }

	private static bool CheckClear() { }

	private static void Clear() { }

	public static int Complete(int p_intId) { }

	public static int Complete(string p_id) { }

	public static int Complete(Tweener p_tweener) { }

	public static int Complete(object p_target) { }

	public static int Complete(Sequence p_sequence) { }

	public static int Complete() { }

	public static void DisableOverwriteManager() { }

	private static void DoFilteredComplete(int p_index, bool p_optionalBool) { }

	private static int DoFilteredIteration(object p_filter, FilterFunc p_operation, bool p_collectionChanger, bool p_optionalBool) { }

	private static int DoFilteredIteration(object p_filter, FilterFunc p_operation, bool p_collectionChanger) { }

	private static void DoFilteredKill(int p_index, bool p_optionalBool) { }

	private static void DoFilteredPause(int p_index, bool p_optionalBool) { }

	private static void DoFilteredPlay(int p_index, bool p_skipDelay) { }

	private static void DoFilteredPlayBackwards(int p_index, bool p_optionalBool) { }

	private static void DoFilteredPlayForward(int p_index, bool p_skipDelay) { }

	private static void DoFilteredRestart(int p_index, bool p_skipDelay) { }

	private static void DoFilteredReverse(int p_index, bool p_forcePlay = false) { }

	private static void DoFilteredRewind(int p_index, bool p_skipDelay) { }

	internal static void DoSendMessage(TweenEvent e) { }

	private static void DoUpdate(UpdateType p_updateType, float p_elapsed) { }

	public static void EnableOverwriteManager(bool logWarnings = true) { }

	private void FixedUpdate() { }

	public static Tweener From(object p_target, float p_duration, string p_propName, object p_fromVal, bool p_isRelative) { }

	public static Tweener From(object p_target, float p_duration, string p_propName, object p_fromVal) { }

	public static Tweener From(object p_target, float p_duration, TweenParms p_parms) { }

	[CompilerGenerated]
	internal static bool get_isUpdateLoop() { }

	public static int get_totTweens() { }

	private static List<ABSTweenPlugin> GetPlugins() { }

	public static List<Tweener> GetTweenersByTarget(object p_target, bool p_includeNestedTweens) { }

	public static TweenInfo[] GetTweenInfos() { }

	public static List<IHOTweenComponent> GetTweensById(string p_id, bool p_includeNestedTweens) { }

	public static List<IHOTweenComponent> GetTweensByIntId(int p_intId, bool p_includeNestedTweens) { }

	public static void Init() { }

	public static void Init(bool p_permanentInstance) { }

	public static void Init(bool p_permanentInstance, bool p_renameInstanceToCountTweens, bool p_allowOverwriteManager) { }

	public static bool IsLinkedTo(object p_target) { }

	public static bool IsTweening(int p_id) { }

	public static bool IsTweening(object p_target) { }

	public static bool IsTweening(string p_id) { }

	public static int Kill() { }

	public static int Kill(Sequence p_sequence) { }

	public static int Kill(Tweener p_tweener) { }

	public static int Kill(int p_intId) { }

	public static int Kill(string p_id) { }

	public static int Kill(object p_target) { }

	private void LateUpdate() { }

	private static void NewTweenInstance() { }

	private void OnApplicationQuit() { }

	private void OnDestroy() { }

	private void OnDrawGizmos() { }

	public static int Pause(Sequence p_sequence) { }

	public static int Pause(object p_target) { }

	public static int Pause(string p_id) { }

	public static int Pause() { }

	public static int Pause(Tweener p_tweener) { }

	public static int Pause(int p_intId) { }

	public static int Play(bool p_skipDelay) { }

	public static int Play(Tweener p_tweener, bool p_skipDelay) { }

	public static int Play(Tweener p_tweener) { }

	public static int Play(int p_intId, bool p_skipDelay) { }

	public static int Play(int p_intId) { }

	public static int Play(string p_id, bool p_skipDelay) { }

	public static int Play(string p_id) { }

	public static int Play(object p_target, bool p_skipDelay) { }

	public static int Play(object p_target) { }

	public static int Play() { }

	public static int Play(Sequence p_sequence) { }

	public static int PlayBackwards() { }

	public static int PlayBackwards(Sequence p_sequence) { }

	public static int PlayBackwards(Tweener p_tweener) { }

	public static int PlayBackwards(int p_intId) { }

	public static int PlayBackwards(string p_id) { }

	public static int PlayBackwards(object p_target) { }

	public static int PlayForward(Tweener p_tweener, bool p_skipDelay) { }

	public static int PlayForward(Tweener p_tweener) { }

	public static int PlayForward(object p_target, bool p_skipDelay) { }

	public static int PlayForward(string p_id) { }

	public static int PlayForward(string p_id, bool p_skipDelay) { }

	public static int PlayForward(int p_intId) { }

	public static int PlayForward(int p_intId, bool p_skipDelay) { }

	public static int PlayForward(bool p_skipDelay) { }

	public static int PlayForward() { }

	public static int PlayForward(Sequence p_sequence) { }

	public static int PlayForward(object p_target) { }

	public static Tweener Punch(object p_target, float p_duration, TweenParms p_parms, float p_punchAmplitude = 0.5, float p_punchPeriod = 0.1) { }

	public static Tweener Punch(object p_target, float p_duration, string p_propName, object p_fromVal, bool p_isRelative, float p_punchAmplitude = 0.5, float p_punchPeriod = 0.1) { }

	public static Tweener Punch(object p_target, float p_duration, string p_propName, object p_fromVal, float p_punchAmplitude = 0.5, float p_punchPeriod = 0.1) { }

	internal static void RemoveFromTweens(IHOTweenComponent p_tween) { }

	public static int Restart() { }

	public static int Restart(object p_target) { }

	public static int Restart(object p_target, bool p_skipDelay) { }

	public static int Restart(string p_id) { }

	public static int Restart(string p_id, bool p_skipDelay) { }

	public static int Restart(int p_intId) { }

	public static int Restart(int p_intId, bool p_skipDelay) { }

	public static int Restart(Tweener p_tweener, bool p_skipDelay) { }

	public static int Restart(Sequence p_sequence) { }

	public static int Restart(Tweener p_tweener) { }

	public static int Restart(bool p_skipDelay) { }

	public static int Reverse(object p_target, bool p_forcePlay = false) { }

	public static int Reverse(string p_id, bool p_forcePlay = false) { }

	public static int Reverse(int p_intId, bool p_forcePlay = false) { }

	public static int Reverse(Tweener p_tweener, bool p_forcePlay = false) { }

	public static int Reverse(Sequence p_sequence, bool p_forcePlay = false) { }

	public static int Reverse(bool p_forcePlay = false) { }

	public static int Rewind(Tweener p_tweener, bool p_skipDelay) { }

	public static int Rewind(object p_target, bool p_skipDelay) { }

	public static int Rewind(string p_id) { }

	public static int Rewind(object p_target) { }

	public static int Rewind(string p_id, bool p_skipDelay) { }

	public static int Rewind(int p_intId, bool p_skipDelay) { }

	public static int Rewind(Tweener p_tweener) { }

	public static int Rewind(Sequence p_sequence) { }

	public static int Rewind(int p_intId) { }

	public static int Rewind(bool p_skipDelay) { }

	public static int Rewind() { }

	[CompilerGenerated]
	private static void set_isUpdateLoop(bool value) { }

	private static void SetGOName() { }

	public static Tweener Shake(object p_target, float p_duration, string p_propName, object p_fromVal, float p_shakeAmplitude = 0.1, float p_shakePeriod = 0.12) { }

	public static Tweener Shake(object p_target, float p_duration, string p_propName, object p_fromVal, bool p_isRelative, float p_shakeAmplitude = 0.1, float p_shakePeriod = 0.12) { }

	public static Tweener Shake(object p_target, float p_duration, TweenParms p_parms, float p_shakeAmplitude = 0.1, float p_shakePeriod = 0.12) { }

	private void StartCoroutines() { }

	private IEnumerator StartCoroutines_StartTimeScaleIndependentUpdate() { }

	private static IEnumerator TimeScaleIndependentUpdate() { }

	public static Tweener To(object p_target, float p_duration, string p_propName, object p_endVal) { }

	public static Tweener To(object p_target, float p_duration, string p_propName, object p_endVal, bool p_isRelative) { }

	public static Tweener To(object p_target, float p_duration, TweenParms p_parms) { }

	private void Update() { }

}
