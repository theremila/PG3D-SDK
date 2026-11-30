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
	private sealed class 丈与丌丐七丛丆丕专 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丈与丌丐七丛丆丕专(int <>1__state) { }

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

	internal static string 一丛世业丈三三丘业; //Field offset: 0x0
	private static string 下且东七丁东丗丛丁; //Field offset: 0x8
	[CompilerGenerated]
	private static Action<Boolean> 专丅丘七丗丑世丐丒; //Field offset: 0x10
	internal static string 丅丌万丒丄丁丂下不; //Field offset: 0x18
	public ReconnectInterface reconnectInterface; //Field offset: 0x20
	public OnlineModeController mode; //Field offset: 0x28
	public float timerShowNotConnectToRoom; //Field offset: 0x30
	internal SceneInfo 丛丞丌丌丘下万下不; //Field offset: 0x38
	internal 丂丐丒专丗不丛不不 丁世丏丛丅丞业丄丗; //Field offset: 0x40
	internal bool 东丕丒下丕丆丟丏丅; //Field offset: 0x48
	private IDisposable 三丁下丗丕丏丟且丝; //Field offset: 0x50
	private GameController 丗丒丌丒丙七丈丘一; //Field offset: 0x58
	internal bool 丕不丑下且丘丕丒丙; //Field offset: 0x60
	internal bool 下丟丌丄丄丟丈丈东; //Field offset: 0x61
	internal bool 不丕丝不丝丛丞七丙; //Field offset: 0x62
	internal bool 丈上丘丏世丄丂丕丈; //Field offset: 0x63
	internal bool 丏丛丙丟上丞上且下; //Field offset: 0x64
	private SceneInfo 丈东丂专丈丘丒丒专; //Field offset: 0x68
	private 丂丐丒专丗不丛不不 丗丌专丂丝丑丄丐东; //Field offset: 0x70
	private bool 丝下万丁丅不丙丆丝; //Field offset: 0x78
	internal bool 丞丏三丌丐万丙丅丄; //Field offset: 0x79
	internal bool 丘丂一一丞丕丝丕丞; //Field offset: 0x7A
	private float 丙丕丅与丕丛一下七; //Field offset: 0x7C
	internal bool 丂不与丁丘丂丐丌三; //Field offset: 0x80
	internal bool 东丂丌丁丛一专且丌; //Field offset: 0x81
	private float 丟丑与丌上三东丏世; //Field offset: 0x84
	private float 下丆丝东丒丄且上丈; //Field offset: 0x88
	private int 丅丐丞丈丒万丏丑丒; //Field offset: 0x8C
	private bool 不专与丛万丄丑下丐; //Field offset: 0x90
	private int 丕与丑专丑丂丄专不; //Field offset: 0x94
	private bool 丗丄丒丒丙丟业丐且; //Field offset: 0x98
	internal DisconnectActionType 一丄丞丈七丝丈丙丈; //Field offset: 0x9C
	private float 丟丕三丘万下丂丘丑; //Field offset: 0xA0
	private bool 丌丂丄丗丐不与丛三; //Field offset: 0xA4
	private bool 丄丁七丞丛下不丈万; //Field offset: 0xA5
	private string 一丛丗丂丄丒不丌丌; //Field offset: 0xA8
	private bool 三丞东七专三丁丕丙; //Field offset: 0xB0

	internal static event Action<Boolean> 专丅丘七丗丑世丐丒
	{
		[CompilerGenerated]
		internal add { } //Length: 261
		[CompilerGenerated]
		internal remove { } //Length: 261
	}

	internal bool 丁上一上丙丝丛上与
	{
		internal get { } //Length: 93
	}

	internal bool 上丁七世万丝丗丗专
	{
		internal get { } //Length: 64
	}

	private static InGameConnection() { }

	public InGameConnection() { }

	public void AfterInitialization() { }

	public void Awake() { }

	public void Initialize() { }

	public void OnCancelButtonClick(object 丂且一丙丅丄丆丕下, EventArgs 三丆专丒丆丙丗丕上) { }

	public void OnCancelButtonClick() { }

	private void OnConnectedToMaster() { }

	private void OnConnectionFail(int 下丕丕下丕丌丑丂丝) { }

	private void OnDestroy() { }

	private void OnDisconnectedFromPhoton() { }

	private void OnFailedToConnectToPhoton(int 丑丆专丗丝丙一丝业) { }

	private void OnJoinedRoom() { }

	private void OnLeftRoom() { }

	private void OnPhotonJoinRoomFailed(bool 万丞且丛下专丘下丆 = false) { }

	private void OnPhotonPlayerPropertiesChanged(Object[] 万业东上丆丛不三丙) { }

	private void Update() { }

	private void 一丅下万丝丅丑丑七(bool 丄且丏丝丙丌业世专) { }

	private void 一业与丗丐丛丙上专(string 三上上丒东丘丝一丅) { }

	private void 丂丕专丘且丒丄丏丝() { }

	internal void 丂丟专一丅丒下丅且(SceneInfo 丝丂丌丆丟七七丈三, 丂丐丒专丗不丛不不 上丕上与丁丅丈万丈) { }

	internal void 丂丟专一丅丒下丅且(SceneInfo 丝丂丌丆丟七七丈三) { }

	private void 七丟三丑丝不业与七() { }

	private void 丄丟丕七丛上丈丝丆(float 与丒丘一丌不万万丘) { }

	private void 万且世丏丈丈世丆丑() { }

	private bool 丈万丘业丈与丗丘丗() { }

	private void 三丕万下三丑七丙与(string 东一丄丕丞丘七丝与) { }

	internal void 上东下丁丆丏丅丄丟() { }

	private bool 丌七丛丂丟七丗一三() { }

	internal bool 丌丕丗万丌丗一丐丝() { }

	internal void 丐丈丙丏丅丟丟丘丘() { }

	internal bool 丑丆丌世丌专丕丙不(bool 丗上上丐上丘且丞且 = false) { }

	[CompilerGenerated]
	internal static void 丑丝丈丞万东丐丗与(Action<Boolean> 丞丟丟上七丗不下丐) { }

	private void 丒丑万丑丝丄丌丟丘() { }

	private void 丗与丟专三丂丘上丈() { }

	internal void 世丘丞丟东丏丌东东() { }

	private void 世丝丄丈丙丞上丈且() { }

	[IteratorStateMachine(typeof(丈与丌丐七丛丆丕专))]
	private IEnumerator 丙丐丝丟丙丈丌丛丟() { }

	internal void 丙专一丈世丛丛东专(string 下丕丕下丕丌丑丂丝) { }

	[CompilerGenerated]
	internal static void 丛丂七丄丕不丕丁丄(Action<Boolean> 丞丟丟上七丗不下丐) { }

	private void 东丌丏丕丏丐三一丂() { }

	private void 丝世丅丆且丆丆丞东(float 与丒丘一丌不万万丘) { }

	private void 丞丑丙专丌七丕丂世() { }

	private void 丟丌丙东万不不业一() { }

	internal bool 丟丕一丁七丕丘丐上() { }

}
