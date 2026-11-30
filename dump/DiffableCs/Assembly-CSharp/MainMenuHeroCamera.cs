//Type is in global namespace

internal sealed class MainMenuHeroCamera : MonoBehaviour
{
	internal class FortItemsOverrideController
	{
		[丁丕三且不丐丗丂丈]
		public string ForItem; //Field offset: 0x10
		public 三丆丑与世丐丞丏丆 FortSlot; //Field offset: 0x18
		public AnimatorOverrideController OverrideController; //Field offset: 0x20

		public FortItemsOverrideController() { }

	}

	internal class LobbyItemsOverrideController
	{
		[丁丕三且不丐丗丂丈]
		public string ForItem; //Field offset: 0x10
		public AnimatorOverrideController OverrideController; //Field offset: 0x18
		public LobbyItemSlot Slot; //Field offset: 0x20

		public LobbyItemsOverrideController() { }

	}

	internal class TasksGSMoveCameraItemsOverrideController
	{
		public string ForItem; //Field offset: 0x10
		public AnimatorOverrideController OverrideController; //Field offset: 0x18

		public TasksGSMoveCameraItemsOverrideController() { }

	}

	[CompilerGenerated]
	private sealed class 万丒丆万丈丅一下丑
	{
		public string taskId; //Field offset: 0x10

		public 万丒丆万丈丅一下丑() { }

		internal bool 东与丏三不万上丈上(TasksGSMoveCameraItemsOverrideController val) { }

	}

	[CompilerGenerated]
	private sealed class 丈丏与不三丄丝丝丄
	{
		public 上丝与丘丅丕丄丝一 item; //Field offset: 0x10

		public 丈丏与不三丄丝丝丄() { }

		internal bool 丂丕丒丁丘丞丟丅丛(LobbyItemsOverrideController val) { }

		internal bool 且丏丟丕与丙丟七业(LobbyItemsOverrideController val) { }

	}

	[CompilerGenerated]
	private sealed class 丈丘专一丏丝不专三
	{
		public 丐丏丕丕业丁专丙丞 item; //Field offset: 0x10

		public 丈丘专一丏丝不专三() { }

		internal bool 丂丕丒丁丘丞丟丅丛(FortItemsOverrideController val) { }

		internal bool 且丏丟丕与丙丟七业(FortItemsOverrideController val) { }

	}

	internal enum 三丂三丈丛东丛七丑 : int
	{
		Common = 0,
		Low = 1,
		Hight = 2,
	}

	[CompilerGenerated]
	private sealed class 下丑丝世且丑下一丒
	{
		public 上丝与丘丅丕丄丝一 item; //Field offset: 0x10

		public 下丑丝世且丑下一丒() { }

		internal bool 丆丕专专丏不丌丁七(LobbyItemsOverrideController val) { }

		internal bool 丘丐丑下丑丗丘丐专(LobbyItemsOverrideController val) { }

	}

	internal enum 丌丐丆丐丏万丁丟丑 : int
	{
		ToIdle = 0,
		ToSettings = 1,
		ToSocial = 2,
		ToLeaderboards = 3,
		ToGacha = 4,
		ToItem = 5,
		ToFort = 6,
		ToCharacterSelect = 7,
	}

	[CompilerGenerated]
	private sealed class 不专世丝丒与丑丗且 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public MainMenuHeroCamera <>4__this; //Field offset: 0x20
		public float delay; //Field offset: 0x28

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
		public 不专世丝丒与丑丗且(int <>1__state) { }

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

	[CompilerGenerated]
	private sealed class 丗丙丂丅丛万不丑丛 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public MainMenuHeroCamera <>4__this; //Field offset: 0x20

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
		public 丗丙丂丅丛万不丑丛(int <>1__state) { }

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

	[CompilerGenerated]
	private static MainMenuHeroCamera <专业东丑丐丘丈丞丟>k__BackingField; //Field offset: 0x0
	private static 专上一丒专丗丟丙丘 三丈丐丅丁东丂丕丙; //Field offset: 0x8
	private Animator 丂万丆世丈业丈丌丄; //Field offset: 0x20
	private 丗丞七丛丑七丅丁丕<三丂三丈丛东丛七丑> 一专丕丅丅丝东丏丄; //Field offset: 0x28
	[SerializeField]
	private 三丂三丈丛东丛七丑 _currentCameraPreset; //Field offset: 0x30
	private FortCameraAnimator 世丅万丁丕丑万世丟; //Field offset: 0x38
	private Camera 万万丘丑不丗一专丙; //Field offset: 0x40
	private UICamera 三丌一万丕丄丑丒丂; //Field offset: 0x48
	[CompilerGenerated]
	private bool <丞丌丞不万三丒丗东>k__BackingField; //Field offset: 0x50
	internal bool 丐不丒专丐上丄与丟; //Field offset: 0x51
	private bool 丘万下丂丒专下专丂; //Field offset: 0x52
	[SerializeField]
	private GameObject _cameraHolder; //Field offset: 0x58
	private Coroutine 丗丅丅专丈丆一丘丘; //Field offset: 0x60
	private bool 丂上一丞三不丏丙世; //Field offset: 0x68
	[SerializeField]
	private List<TasksGSMoveCameraItemsOverrideController> _tasksGSMoveCameraItemsOverrideControllers; //Field offset: 0x70
	[SerializeField]
	private List<LobbyItemsOverrideController> _lobbyItemsOverrideControllers; //Field offset: 0x78
	[SerializeField]
	private List<FortItemsOverrideController> _fortItemsOverrideControllers; //Field offset: 0x80
	private Vector3 与三丐丙丟丛丒丛丒; //Field offset: 0x88
	private Quaternion 丟丐丞三丐丕且丝丙; //Field offset: 0x94
	private float 世丂丛丂丏丅丆一专; //Field offset: 0xA4
	private float 业丕丈丆万上一丐上; //Field offset: 0xA8
	[Range(0, 1)]
	[SerializeField]
	private float _changePresetTime; //Field offset: 0xAC
	[Range(0, 1.5)]
	[SerializeField]
	private float _mixTimeSecs; //Field offset: 0xB0
	private float 丆不丕丞且丑丑丟万; //Field offset: 0xB4
	private 三丂三丈丛东丛七丑 丐上丄不丄下丈上丆; //Field offset: 0xB8
	[SerializeField]
	private Vector3 _overridePositionIncrement; //Field offset: 0xBC
	[SerializeField]
	private Vector3 _overrideRotationIncrement; //Field offset: 0xC8
	[Header("<<= Position pressets =>>")]
	[SerializeField]
	private Vector3 _lowPositionPreset; //Field offset: 0xD4
	[SerializeField]
	private Vector3 _lowRotationPreset; //Field offset: 0xE0
	[SerializeField]
	private Vector3 _hightPositionPreset; //Field offset: 0xEC
	[SerializeField]
	private Vector3 _hightRotationPreset; //Field offset: 0xF8
	private Transform 丈业丑丕丂丂丞丐丞; //Field offset: 0x108
	private bool 丌丆不丈丙丄丐丅丌; //Field offset: 0x110
	private bool 丟且丞东丈丝丄丁东; //Field offset: 0x111

	private FortCameraAnimator 丅丆丑世丙业丈丛丒
	{
		private get { } //Length: 141
	}

	internal UICamera 上丈丟丑丕七丝上丒
	{
		internal get { } //Length: 176
	}

	internal Camera 不专专丙丄东业业下
	{
		internal get { } //Length: 141
	}

	private Transform 与丛丒与丝不丈丌丄
	{
		private get { } //Length: 156
	}

	private Animator 丐丘丕丘丑丂世丟上
	{
		private get { } //Length: 141
	}

	internal bool 丑三丆丂下三上业丂
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	internal static MainMenuHeroCamera 丒丘丆丒丟丕万东东
	{
		[CompilerGenerated]
		internal get { } //Length: 54
		[CompilerGenerated]
		private set { } //Length: 81
	}

	internal static 专上一丒专丗丟丙丘 丕丆丝丘丝业七下丌
	{
		internal get { } //Length: 55
	}

	private bool 世且三且丏丅且丈丐
	{
		private get { } //Length: 19
	}

	public MainMenuHeroCamera() { }

	private void Awake() { }

	public bool CanZoomTo(丐丏丕丕业丁专丙丞 世丅丐丆丘业丂丒丂) { }

	public bool CanZoomTo(上丝与丘丅丕丄丝一 世丅丐丆丘业丂丒丂) { }

	private void LateUpdate() { }

	public void MixPosition(float 且上丌丙专丅且专且, bool 世业业且业与丟不丛) { }

	public void OnCloseMinigamesGui() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void OnOpenSingleModePanel() { }

	public void PlayAnimation(丌丐丆丐丏万丁丟丑 丗丘丌丐丌丆不丛丅) { }

	public void PlayCloseCharacters() { }

	public void PlayCloseGift() { }

	public void PlayCloseOptions() { }

	public void PlayFortItemZoom(FortItemGroupType 丒丝七丂丄与下丕丛, string 丟东不万上不丌丆且 = "") { }

	public void PlayFortSlotZoom(FortItemGroupType 丒丝七丂丄与下丕丛) { }

	public void PlayFromItem() { }

	public void PlayLobbyItemZoom(上丝与丘丅丕丄丝一 世丅丐丆丘业丂丒丂) { }

	public void PlayOpenCharacters() { }

	public void PlayOpenOptions() { }

	public void PlayOpenSocial() { }

	public void PlayShowGift() { }

	public void PlayTaskGSMoveAnimation(string 丆丒不丘与一丞不丒) { }

	public void ToFort() { }

	public void ToLobby() { }

	[CompilerGenerated]
	internal bool 丂丆丒丄丙丁万丕不() { }

	private void 七业丁丆上丞专丅丈() { }

	private void 丄丐丞不丛丄下丗丐() { }

	private void 丄东东丈丌丂丐丁丒() { }

	private void 丅丘丝下丑三丞且丛(Camera 丏丘专三丌万上上丕) { }

	private void 丆一丂世且丌丆丅东(bool 丞丟丟上七丗不下丐) { }

	private void 万丏丅七丆丙丗丟丒() { }

	private Transform 三丄丈三丛丛三丒丟() { }

	private void 三丕专丗丝丒上且专() { }

	private void 上一丂东丝业丅丁丄() { }

	private FortCameraAnimator 不东三一丕丝与东丑() { }

	private void 与丄丕丈东丞丛世专(三一丈七东丆丙丟丞 万丆丐丌一与下万丏) { }

	private void 丏丝丂一世丑且丘丝(bool 丝丁业丂与丏丅丙丝) { }

	internal UICamera 丐丏东丄丝丛丑七万() { }

	[IteratorStateMachine(typeof(丗丙丂丅丛万不丑丛))]
	private IEnumerator 丐东三丐丘丌与丗专() { }

	[CompilerGenerated]
	internal static MainMenuHeroCamera 丑下与丕一丈丅丁丛() { }

	[CompilerGenerated]
	private void 专丘丄丆上丗东丞丏(bool 丞丟丟上七丗不下丐) { }

	private void 丗丂专丅丙丝丕三丌() { }

	[CompilerGenerated]
	private static void 丗丕丑丞丒世丁丕三(MainMenuHeroCamera 丞丟丟上七丗不下丐) { }

	private void 丗世丝丆丁万业专业() { }

	private Animator 且丈丌丝七东上丏丁() { }

	internal static 专上一丒专丗丟丙丘 丕丐万不丐丅丅丅丐() { }

	internal void 丘丙不专丄七丌业下(三丂三丈丛东丛七丑 丏丘丒丕丌丅与丒丙, bool 丁与不丛丑上与丁一 = true, bool 丟丒丛一丏一与丂一 = false) { }

	private void 丙丄丟业一万丅丅丁(float 且丝丌丈丂丏丅万不, out Vector3 丝不丗丙丏丌万丌丂, out Quaternion 丒七丂专东丝丄丛与) { }

	private bool 丙专万业下丒丈丘丙() { }

	private void 业丕丗世与世专与丞() { }

	[IteratorStateMachine(typeof(不专世丝丒与丑丗且))]
	private IEnumerator 丛与丞丅万丟万丟丄(float 丄专丄世与与丆丏丙) { }

	internal Camera 丛丐丟丝丘七丏丑丛() { }

	internal bool 丟三丛七丏丟丝丅丟() { }

	internal 三丂三丈丛东丛七丑 丟丟七丅丙丐丌丈万() { }

}
