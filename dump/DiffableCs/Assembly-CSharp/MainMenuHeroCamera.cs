//Type is in global namespace

internal sealed class MainMenuHeroCamera : MonoBehaviour
{
	internal class FortItemsOverrideController
	{
		[业丕且丆不不与世世]
		public string ForItem; //Field offset: 0x10
		public 丏一七丁丞丈丈丞业 FortSlot; //Field offset: 0x18
		public AnimatorOverrideController OverrideController; //Field offset: 0x20

		public FortItemsOverrideController() { }

	}

	internal class LobbyItemsOverrideController
	{
		[业丕且丆不不与世世]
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
	private sealed class 一丌丏与丄与丄丁丗
	{
		public 丁下丝丕丞丈不丘与 item; //Field offset: 0x10

		public 一丌丏与丄与丄丁丗() { }

		internal bool 丄丟丏丒与东丂专且(LobbyItemsOverrideController val) { }

		internal bool 与一丒专丄七三且丆(LobbyItemsOverrideController val) { }

	}

	internal enum 丁丏丂下丗丞上丛三 : int
	{
		Common = 0,
		Low = 1,
		Hight = 2,
	}

	[CompilerGenerated]
	private sealed class 七三丙丑丛专丞丛丁 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 七三丙丑丛专丞丛丁(int <>1__state) { }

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

	internal enum 丄上丑丙丝丗业下丄 : int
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
	private sealed class 万一专丆且丘不万丒
	{
		public 丁下丝丕丞丈不丘与 item; //Field offset: 0x10

		public 万一专丆且丘不万丒() { }

		internal bool 丄丟专丑业三七下丑(LobbyItemsOverrideController val) { }

		internal bool 与丁丟不丌丟专一三(LobbyItemsOverrideController val) { }

	}

	[CompilerGenerated]
	private sealed class 丈业业丞且丛丏丌丒
	{
		public string taskId; //Field offset: 0x10

		public 丈业业丞且丛丏丌丒() { }

		internal bool 丙一世三丌丟与丘东(TasksGSMoveCameraItemsOverrideController val) { }

	}

	[CompilerGenerated]
	private sealed class 丌丗七丗丒三东万一
	{
		public 丐与丘世一一不丁丕 item; //Field offset: 0x10

		public 丌丗七丗丒三东万一() { }

		internal bool 丄丟丏丒与东丂专且(FortItemsOverrideController val) { }

		internal bool 与一丒专丄七三且丆(FortItemsOverrideController val) { }

	}

	[CompilerGenerated]
	private sealed class 与丗丒丑专七丑丝丄 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 与丗丒丑专七丑丝丄(int <>1__state) { }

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
	private static MainMenuHeroCamera <丛三七七丛世世丆丏>k__BackingField; //Field offset: 0x0
	private static 丗丅丘丕丌丏下上三 丄丘丏一丗丁与丆丛; //Field offset: 0x8
	private Animator 万下七丛一业与丈三; //Field offset: 0x20
	private 丈与丄丘丐专丆三丝<丁丏丂下丗丞上丛三> 丒丝丘丁丐专丝丆丆; //Field offset: 0x28
	[SerializeField]
	private 丁丏丂下丗丞上丛三 _currentCameraPreset; //Field offset: 0x30
	private FortCameraAnimator 丈丛一丙万丅丐万业; //Field offset: 0x38
	private Camera 丝三丄丗专与丛丈业; //Field offset: 0x40
	private UICamera 丞专丄丏丌丘专七丛; //Field offset: 0x48
	[CompilerGenerated]
	private bool <万丞上丏丈下丝不上>k__BackingField; //Field offset: 0x50
	internal bool 与万丞与丞丏世丑丂; //Field offset: 0x51
	private bool 三丛丛七一丟丅丗与; //Field offset: 0x52
	[SerializeField]
	private GameObject _cameraHolder; //Field offset: 0x58
	private Coroutine 上丐不丂下丅上丘专; //Field offset: 0x60
	private bool 丞不丙丙一丏不丒丁; //Field offset: 0x68
	[SerializeField]
	private List<TasksGSMoveCameraItemsOverrideController> _tasksGSMoveCameraItemsOverrideControllers; //Field offset: 0x70
	[SerializeField]
	private List<LobbyItemsOverrideController> _lobbyItemsOverrideControllers; //Field offset: 0x78
	[SerializeField]
	private List<FortItemsOverrideController> _fortItemsOverrideControllers; //Field offset: 0x80
	private Vector3 一丄不丟万丕丗丟且; //Field offset: 0x88
	private Quaternion 下丐上不丞不丐丅丂; //Field offset: 0x94
	private float 一丟世丟丂下万丒丞; //Field offset: 0xA4
	private float 一丞上东丆丛丏世且; //Field offset: 0xA8
	[Range(0, 1)]
	[SerializeField]
	private float _changePresetTime; //Field offset: 0xAC
	[Range(0, 1.5)]
	[SerializeField]
	private float _mixTimeSecs; //Field offset: 0xB0
	private float 丗丁丒丕丈丛丑万丑; //Field offset: 0xB4
	private 丁丏丂下丗丞上丛三 丂且丌不丕丆丏万丟; //Field offset: 0xB8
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
	private Transform 丈万丏万丟丈丐丙丆; //Field offset: 0x108
	private bool 下丕东丞万丒下业丄; //Field offset: 0x110
	private bool 丐丈丒丐丆三丘且一; //Field offset: 0x111

	private Transform 丂丄丈丈丙丐丝下业
	{
		private get { } //Length: 156
	}

	internal static 丗丅丘丕丌丏下上三 七丗与丞下不专三丗
	{
		internal get { } //Length: 55
	}

	private FortCameraAnimator 万上丙丂丑丒丝丂丞
	{
		private get { } //Length: 141
	}

	internal UICamera 与且万东不丆丈丟丛
	{
		internal get { } //Length: 176
	}

	internal static MainMenuHeroCamera 丑一三丏不丞上丅万
	{
		[CompilerGenerated]
		internal get { } //Length: 54
		[CompilerGenerated]
		private set { } //Length: 81
	}

	internal bool 丘三丁丁丛丅丛东丗
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	internal Camera 丝世丒丐下丁丞七丂
	{
		internal get { } //Length: 141
	}

	private bool 丞丈不上一丅三丐丛
	{
		private get { } //Length: 19
	}

	private Animator 丞丒丏万丌丄七万丗
	{
		private get { } //Length: 141
	}

	public MainMenuHeroCamera() { }

	private void Awake() { }

	public bool CanZoomTo(丐与丘世一一不丁丕 万丙且丕丑丛丕下下) { }

	public bool CanZoomTo(丁下丝丕丞丈不丘与 万丙且丕丑丛丕下下) { }

	private void LateUpdate() { }

	public void MixPosition(float 东丞丏丒专三丐且与, bool 丌丆业丟七丅丐丁专) { }

	public void OnCloseMinigamesGui() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void OnOpenSingleModePanel() { }

	public void PlayAnimation(丄上丑丙丝丗业下丄 三丛业一三丝丅丝上) { }

	public void PlayCloseCharacters() { }

	public void PlayCloseGift() { }

	public void PlayCloseOptions() { }

	public void PlayFortItemZoom(FortItemGroupType 丄七丟丐丏丄丄且业, string 丂不七丄世万丁丆世 = "") { }

	public void PlayFortSlotZoom(FortItemGroupType 丄七丟丐丏丄丄且业) { }

	public void PlayFromItem() { }

	public void PlayLobbyItemZoom(丁下丝丕丞丈不丘与 万丙且丕丑丛丕下下) { }

	public void PlayOpenCharacters() { }

	public void PlayOpenOptions() { }

	public void PlayOpenSocial() { }

	public void PlayShowGift() { }

	public void PlayTaskGSMoveAnimation(string 丅一下丒丁丛东且专) { }

	public void ToFort() { }

	public void ToLobby() { }

	private void 一三丅丆下丏业丌丌(bool 丞丟丙丅下万丒丙七) { }

	private void 丁丂且业世丛丒丁且() { }

	internal static 丗丅丘丕丌丏下上三 丄丈丈丗丑三七丛上() { }

	private Animator 丄丙三丙丂丟专丏丞() { }

	private void 丆丁丙下万丛且丟一() { }

	private FortCameraAnimator 丆且丞丗业专七下丁() { }

	[IteratorStateMachine(typeof(七三丙丑丛专丞丛丁))]
	private IEnumerator 丈与丆丝不东丙丆丘(float 丘丗丙上且三丒丏丛) { }

	private void 上万丟丞丂丂丟世丟() { }

	private Transform 上不丏丈下丏丈且一() { }

	private void 下丁业丈丈丆丛不丘(丞且世东丟世万丒东 丑丒丆丐丕专下与丂) { }

	[CompilerGenerated]
	internal static MainMenuHeroCamera 丌丗丆丌不丑丝世下() { }

	[CompilerGenerated]
	private static void 丌且丏丗且丞丐丟东(MainMenuHeroCamera 丞丟丙丅下万丒丙七) { }

	private void 与丑丑三丁一丌丄丅(Camera 不丞丁七丆丞世万丞) { }

	internal bool 丏上丝万世业丟三不() { }

	private void 丐七丅业业与业丅丝() { }

	[IteratorStateMachine(typeof(与丗丒丑专七丑丝丄))]
	private IEnumerator 丐丏丏丒丐与丒三丈() { }

	private void 丐丕东丄世丟与下丞() { }

	[CompilerGenerated]
	private void 丑丗丟丆丙丏丂丐丈(bool 丞丟丙丅下万丒丙七) { }

	internal Camera 专与丅丝丟丄丒丙万() { }

	[CompilerGenerated]
	internal bool 丗丘丟丁七丞丝与丛() { }

	private void 且一丂丒业丈专丝业() { }

	private void 丕七丆丈下丝且丞丑() { }

	private void 丘七丞丕丞丞三丒下() { }

	private void 业丆丒丏丞专专丕且(bool 丞东三丈丏不与丟丛) { }

	internal UICamera 业与世丐丘专丘丄丌() { }

	internal 丁丏丂下丗丞上丛三 丛下世丗丝三与丞丕() { }

	private void 丝丅且丌世不丘丘上(float 丌丌一丈且丟七三丐, out Vector3 丌丅与丙丈三丟不三, out Quaternion 下上丑丝丘丌且丈不) { }

	private bool 丝万万丕不丂丄丆东() { }

	private void 丞丞东且丂丘丆一上() { }

	internal void 丟丕上丞丝不丟丙丕(丁丏丂下丗丞上丛三 丘丈三丑丆不业丅丒, bool 三丑世一丂丝丟丅丑 = true, bool 专万丞丈万世且与下 = false) { }

}
