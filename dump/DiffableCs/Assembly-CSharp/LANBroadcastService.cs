//Type is in global namespace

public sealed class LANBroadcastService : MonoBehaviour
{
	private enum 丁世三七丞上丒不丁 : int
	{
		NotActive = 0,
		Searching = 1,
		Announcing = 2,
	}

	internal sealed class 丂丌丟丟专丁丂丝丁 : MulticastDelegate
	{

		public 丂丌丟丟专丁丂丝丁(object 业丌丑业下丑丄丑丛, IntPtr 东专丝丛下下专丁丗) { }

		public override IAsyncResult BeginInvoke(AsyncCallback 丑一丁丒丈丂丕丛丘, object 业丌丑业下丑丄丑丛) { }

		public override void EndInvoke(IAsyncResult 丐丈丗丗丟丟三丅丌) { }

		public override void Invoke() { }

	}

	internal struct 与世专七丏东七三专
	{
		public string 三丑业丒丄丅丕丒一; //Field offset: 0x0
		public string 丐下丄丆丏世丁一一; //Field offset: 0x8
		public string 东丂三丑不东一丛丙; //Field offset: 0x10
		public int 下丝丙不且丈丕万丞; //Field offset: 0x18
		public int 丄丂丕丘东东丟丛丕; //Field offset: 0x1C
		public string 下且丐丕丌且丅丏丑; //Field offset: 0x20
		public float 丘不丛丄丈丟上丙丐; //Field offset: 0x28
		public int 丏与丈七且丏丌丂丗; //Field offset: 0x2C
		public string 丙丛与丑丂七丑丙丌; //Field offset: 0x30

	}

	internal sealed class 丗七丑上丈丈丞专丟 : MulticastDelegate
	{

		public 丗七丑上丈丈丞专丟(object 业丌丑业下丑丄丑丛, IntPtr 东专丝丛下下专丁丗) { }

		public override IAsyncResult BeginInvoke(string 丗丏与丛世七世丕丐, AsyncCallback 丑一丁丒丈丂丕丛丘, object 业丌丑业下丑丄丑丛) { }

		public override void EndInvoke(IAsyncResult 丐丈丗丗丟丟三丅丌) { }

		public override void Invoke(string 丗丏与丛世七世丕丐) { }

	}

	public 与世专七丏东七三专 serverMessage; //Field offset: 0x20
	private string 与丄丑专丌丄万一丁; //Field offset: 0x58
	private 丁世三七丞上丒不丁 丑上万东业丐丅三丏; //Field offset: 0x60
	public List<与世专七丏东七三专> lstReceivedMessages; //Field offset: 0x68
	private 丗七丑上丈丈丞专丟 丑丝且丛万东丄丕丞; //Field offset: 0x70
	private 丂丌丟丟专丁丂丝丁 丏丐且丙不三丐丟丁; //Field offset: 0x78
	private float 一丛丑丞丁七丑丆一; //Field offset: 0x80
	private float 丞一下丞丈且七且丟; //Field offset: 0x84
	private string 丟丅丈上丐丒丅丅丌; //Field offset: 0x88

	public string 业专丙万丂世丌丄专
	{
		 get { } //Length: 5
	}

	public LANBroadcastService() { }

	public string get_Message() { }

	private void Start() { }

	public void StartAnnounceBroadCasting() { }

	public void StartSearchBroadCasting(丗七丑上丈丈丞专丟 与下丗东专七丑七丛) { }

	public void StopBroadCasting() { }

	private void Update() { }

	private void 一丝七万丁丐三三一() { }

	private void 丌世三东丌丞丗万丂() { }

	private void 丏丈业下七且丘丞丆() { }

	private void 专丈丘丘七专丏世丌() { }

	private void 且业东一丑丆丏下丞() { }

	private void 丙丝下上七丈下东丆() { }

	private void 业丏世丐七丌世三丂(IAsyncResult 丁业丌且与三丁丘丄) { }

}
