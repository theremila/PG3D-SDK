//Type is in global namespace

public class InGameConnection : MonoBehaviour
{
	public enum DisconnectActionType : int
	{
		Exit = 0,
		Reconnect = 1,
		RandomGame = 2,
		SelectNewMap = 3,
		ChangeRoomMatchmaking = 4,
	}

	[CompilerGenerated]
	private sealed class 三不丆丅一下丞丏丗 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public InGameConnection <>4__this; //Field offset: 0x20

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
		public 三不丆丅一下丞丏丗(int <>1__state) { }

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

	internal static string 与丘上七丕且下丂与; //Field offset: 0x0
	private static string 丏丘业丘丂丅丄丈丛; //Field offset: 0x8
	[CompilerGenerated]
	private static Action<Boolean> 万丌三丅丁丑丑丑七; //Field offset: 0x10
	internal static string 世下世丁业专丁业丏; //Field offset: 0x18
	public ReconnectInterface reconnectInterface; //Field offset: 0x20
	public OnlineModeController mode; //Field offset: 0x28
	public float timerShowNotConnectToRoom; //Field offset: 0x30
	internal SceneInfo 下丂三丁丕丙万东东; //Field offset: 0x38
	internal 世不上丒丈丅三丄丛 丑与专与下下丄七丒; //Field offset: 0x40
	internal bool 三丗三丟丝丘专丐一; //Field offset: 0x48
	private IDisposable 丘丅丂丏丈七上丆世; //Field offset: 0x50
	private GameController 上丛丘与丗丒丁丏业; //Field offset: 0x58
	internal bool 丌三丌丄丘丆丆丗丌; //Field offset: 0x60
	internal bool 三专丝丑与业丐丏不; //Field offset: 0x61
	internal bool 万丝丑丒丐丐丕丂与; //Field offset: 0x62
	internal bool 世丈丛世丌丈下三丗; //Field offset: 0x63
	internal bool 东丗业丆上丏三丂丛; //Field offset: 0x64
	private SceneInfo 丛丛丞丁与万丂丁丑; //Field offset: 0x68
	private 世不上丒丈丅三丄丛 专世丙一丐丑专丑丌; //Field offset: 0x70
	private bool 万世丗丏专万丗万与; //Field offset: 0x78
	internal bool 一丕丅丝丘业丒丌丌; //Field offset: 0x79
	internal bool 丁丁丗丄东丆七东丐; //Field offset: 0x7A
	private float 专丙上丙丄与丅与丛; //Field offset: 0x7C
	internal bool 业下丞万丙丗丟丄丗; //Field offset: 0x80
	internal bool 丘一丙丆丐七丙且丟; //Field offset: 0x81
	private float 万丑丑丒丁丏上丆业; //Field offset: 0x84
	private float 下世丘七丛丟丒一与; //Field offset: 0x88
	private int 丌一东丆丆一万丟上; //Field offset: 0x8C
	private bool 下世丞丘丕下且丄丝; //Field offset: 0x90
	private int 丂丆与万专丂东丁丅; //Field offset: 0x94
	private bool 丟丕丕万下业丂丅上; //Field offset: 0x98
	internal DisconnectActionType 且丄丏丕丐丆专上东; //Field offset: 0x9C
	private float 上丐丅一丗丁且丙与; //Field offset: 0xA0
	private bool 丛且丏丁不上一丛丞; //Field offset: 0xA4
	private bool 丁丙七丏丑且丄七丗; //Field offset: 0xA5
	private string 专丂丏专丙丒丆丙丙; //Field offset: 0xA8
	private bool 丕下丕丐丄丈丕业丝; //Field offset: 0xB0

	internal static event Action<Boolean> 万丌三丅丁丑丑丑七
	{
		[CompilerGenerated]
		internal add { } //Length: 261
		[CompilerGenerated]
		internal remove { } //Length: 261
	}

	internal bool 丏且丄丑丛丟丟丆东
	{
		internal get { } //Length: 93
	}

	internal bool 东世三世丙三一七丑
	{
		internal get { } //Length: 64
	}

	private static InGameConnection() { }

	public InGameConnection() { }

	public void AfterInitialization() { }

	public void Awake() { }

	public void Initialize() { }

	public void OnCancelButtonClick() { }

	public void OnCancelButtonClick(object 丑丝东不且丂七且丞, EventArgs 丝一丒丙丕丄一丙丙) { }

	private void OnConnectedToMaster() { }

	private void OnConnectionFail(int 丟一且丗丂丙丝东丂) { }

	private void OnDestroy() { }

	private void OnDisconnectedFromPhoton() { }

	private void OnFailedToConnectToPhoton(int 万丈且不世业不丌丕) { }

	private void OnJoinedRoom() { }

	private void OnLeftRoom() { }

	private void OnPhotonJoinRoomFailed(bool 丅丝三不丘丂世且丆 = false) { }

	private void OnPhotonPlayerPropertiesChanged(Object[] 上专丙世丏丙丈丟专) { }

	private void Update() { }

	private bool 一且专丆一丄丕丙东() { }

	internal bool 一丙丅东丆下丌丞丄() { }

	internal void 丁万丙丈丈丙丄丆丈(string 丟一且丗丂丙丝东丂) { }

	internal bool 丁丒丏丏丘丘丈丙丕() { }

	private bool 丂丒丑丄业专丟三业() { }

	private void 丅丟丑丟丙丙专丈专(string 丘业丑丕丕丅丙与不) { }

	private void 万七专丆丒七专丘丏() { }

	[CompilerGenerated]
	internal static void 丈上世丗丏丁丏丆三(Action<Boolean> 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	internal static void 丈丛一丟丌丛丏丈下(Action<Boolean> 丞丟丙丅下万丒丙七) { }

	private void 三上与丁业丟下三万() { }

	private void 三专丘万上丈与与丞(string 丂与丙丂丐丒七三一) { }

	private void 上丕七丟丆丄东上丏() { }

	private void 丌丛且丘丆专丄丛与() { }

	private void 丏下丄丅上东专丗丅(float 丏一丒上丛丝丏三丌) { }

	private void 丑三丏丈三七丁上丅() { }

	private void 丒三一丕一丛七丏丝() { }

	internal void 丒下丘丏业丝且丈不() { }

	internal void 专下丕东丈专专丝下() { }

	private void 专丗丛丄丄与一丕东() { }

	private void 丘不万下上丅丕与丐() { }

	[IteratorStateMachine(typeof(三不丆丅一下丞丏丗))]
	private IEnumerator 丘丙丂上丈专一专丑() { }

	internal void 丙七丙下丕三七丟丛(SceneInfo 东世丄业专丟下丘丕, 世不上丒丈丅三丄丛 东不丛七丘三丅丑丑) { }

	internal void 丙七丙下丕三七丟丛(SceneInfo 东世丄业专丟下丘丕) { }

	internal bool 丙下丞业上丁一丁丑(bool 丐丙东一丐不丑丁与 = false) { }

	private void 丙且丗一不丁世三丏(bool 不丈丄不且丗丙万丆) { }

	private void 丝下丄下下丛丗丝与() { }

	private void 丝丑业丟一专丅丞专(float 丏一丒上丛丝丏三丌) { }

	internal void 丟丂下丑世下丘专丆() { }

}
