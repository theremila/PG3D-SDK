//Type is in global namespace

public sealed class LANBroadcastService : MonoBehaviour
{
	internal sealed class 丈丏丝一丆丂丝丙丌 : MulticastDelegate
	{

		public 丈丏丝一丆丂丝丙丌(object 万东丕丁不丆丟丌一, IntPtr 丆不丕丝丆丏丄上丟) { }

		public override IAsyncResult BeginInvoke(AsyncCallback 东七下丆且丗东丏丞, object 万东丕丁不丆丟丌一) { }

		public override void EndInvoke(IAsyncResult 丛丁丐丈不下丑丈丈) { }

		public override void Invoke() { }

	}

	internal sealed class 丕丗一下丛下丗专上 : MulticastDelegate
	{

		public 丕丗一下丛下丗专上(object 万东丕丁不丆丟丌一, IntPtr 丆不丕丝丆丏丄上丟) { }

		public override IAsyncResult BeginInvoke(string 丐万丗七一丐丆丙东, AsyncCallback 东七下丆且丗东丏丞, object 万东丕丁不丆丟丌一) { }

		public override void EndInvoke(IAsyncResult 丛丁丐丈不下丑丈丈) { }

		public override void Invoke(string 丐万丗七一丐丆丙东) { }

	}

	internal struct 业与丙丑丅上丐丛丆
	{
		public string 丆下且丞丂丞东丛上; //Field offset: 0x0
		public string 丞七专万丞丐一三丒; //Field offset: 0x8
		public string 丐且丈丑丏丌专丂不; //Field offset: 0x10
		public int 三丕业上丐丕且丙丒; //Field offset: 0x18
		public int 且丅丆世丘且丘与丂; //Field offset: 0x1C
		public string 七丛且下东丞丒不丐; //Field offset: 0x20
		public float 万丁丟不七丟丞丞丞; //Field offset: 0x28
		public int 丟丅丅业丘丛丟丐东; //Field offset: 0x2C
		public string 上专一三下七专东丙; //Field offset: 0x30

	}

	private enum 业专丐丕丅丂丏丌丕 : int
	{
		NotActive = 0,
		Searching = 1,
		Announcing = 2,
	}

	public 业与丙丑丅上丐丛丆 serverMessage; //Field offset: 0x20
	private string 且丟丕丈丗丁丏丆丏; //Field offset: 0x58
	private 业专丐丕丅丂丏丌丕 丟丛丁丄一丗东七丁; //Field offset: 0x60
	public List<业与丙丑丅上丐丛丆> lstReceivedMessages; //Field offset: 0x68
	private 丕丗一下丛下丗专上 三七丐丅丁上且丅不; //Field offset: 0x70
	private 丈丏丝一丆丂丝丙丌 丒七丂下丈万世丆丑; //Field offset: 0x78
	private float 业丟丅业丄丒丕一万; //Field offset: 0x80
	private float 丛万丑丙丙且丁丅三; //Field offset: 0x84
	private string 丆丁万东丘专丒三且; //Field offset: 0x88

	public string 丅丑三丈世丟三专东
	{
		 get { } //Length: 5
	}

	public LANBroadcastService() { }

	public string get_Message() { }

	private void Start() { }

	public void StartAnnounceBroadCasting() { }

	public void StartSearchBroadCasting(丕丗一下丛下丗专上 上丒丅且丙丈专丙丕) { }

	public void StopBroadCasting() { }

	private void Update() { }

	private void 丌与丕上世丙不万丂() { }

	private void 不丟与世丛丕丄丈丛() { }

	private void 丏丁丛东七与丈下丐() { }

	private void 丐丟丏业丂丟一下且() { }

	private void 专丈丏上丅丅丞业丁() { }

	private void 丛丙丙丒世丐万下丐(IAsyncResult 丕丈丐丝业丕丞丏丏) { }

	private void 丝专七丈丒七丈丁丅() { }

}
