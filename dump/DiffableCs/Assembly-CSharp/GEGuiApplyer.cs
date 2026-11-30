//Type is in global namespace

[ExecuteInEditMode]
public class GEGuiApplyer : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 丏业三丒七下丂一丗 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public GEGuiApplyer <>4__this; //Field offset: 0x20
		private int <framesCount>5__2; //Field offset: 0x28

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
		public 丏业三丒七下丂一丗(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	public string resourceName; //Field offset: 0x20
	[HideInInspector]
	[SerializeField]
	internal bool beenApplyed; //Field offset: 0x28
	[HideInInspector]
	[SerializeField]
	internal GameEventOpenChestBase openChestBanner; //Field offset: 0x30
	[HideInInspector]
	[SerializeField]
	internal AbstractGameEventGui gameEventGui; //Field offset: 0x38
	[HideInInspector]
	[SerializeField]
	internal GameEventSetsViewBase setsViewBase; //Field offset: 0x40
	[HideInInspector]
	[SerializeField]
	internal InAppBonusLobbyButtonDependingObject bonusLobbyButton; //Field offset: 0x48
	[HideInInspector]
	[SerializeField]
	internal GameEventExtendedEventInfoView gameEventExtendedEventInfoView; //Field offset: 0x50
	private 丘丌丑专七专七世丈 lastContext; //Field offset: 0x58
	internal bool SkipCheckCanApply; //Field offset: 0x60

	internal 丘丌丑专七专七世丈 Context
	{
		internal get { } //Length: 406
	}

	public GEGuiApplyer() { }

	internal 丘丌丑专七专七世丈 get_Context() { }

	protected override void OnDisable() { }

	internal override void OnEnable() { }

	[IteratorStateMachine(typeof(丏业三丒七下丂一丗))]
	internal override IEnumerator 丄丛丛丝丟上丝专七() { }

	internal override bool 丄丝丏下丕丅丁丝丝() { }

	internal override bool 丘七丈丁一丝丛丕丐() { }

	internal override void 东不丞东丂不丄不丕() { }

}
