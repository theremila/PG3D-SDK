//Type is in global namespace

[AddComponentMenu("NGUI/Tween/Spring Position")]
public class SpringPosition : MonoBehaviour
{
	internal sealed class 三世丌丌丛不丄专丅 : MulticastDelegate
	{

		public 三世丌丌丛不丄专丅(object 万东丕丁不丆丟丌一, IntPtr 丆不丕丝丆丏丄上丟) { }

		public override IAsyncResult BeginInvoke(AsyncCallback 东七下丆且丗东丏丞, object 万东丕丁不丆丟丌一) { }

		public override void EndInvoke(IAsyncResult 丛丁丐丈不下丑丈丈) { }

		public override void Invoke() { }

	}

	public static SpringPosition current; //Field offset: 0x0
	public Vector3 target; //Field offset: 0x20
	public float strength; //Field offset: 0x2C
	public bool worldSpace; //Field offset: 0x30
	public bool ignoreTimeScale; //Field offset: 0x31
	public bool updateScrollView; //Field offset: 0x32
	public 三世丌丌丛不丄专丅 onFinished; //Field offset: 0x38
	[HideInInspector]
	[SerializeField]
	private GameObject eventReceiver; //Field offset: 0x40
	[HideInInspector]
	[SerializeField]
	public string callWhenFinished; //Field offset: 0x48
	private Transform 七三业专丙丄丝上丈; //Field offset: 0x50
	private float 丑与七业下丛上业丂; //Field offset: 0x58
	private UIScrollView 丁丈且丁丛三丒世下; //Field offset: 0x60

	public SpringPosition() { }

	public static SpringPosition Begin(GameObject 丂丄丝丂业一丝丆丟, Vector3 丌丅与丙丈三丟不三, float 专且下业丞丟丝且丛) { }

	private void Start() { }

	private void Update() { }

	private void 丞不丗丄丆不丛下丕() { }

}
