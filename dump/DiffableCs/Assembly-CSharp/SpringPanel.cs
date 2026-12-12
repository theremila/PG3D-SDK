//Type is in global namespace

[AddComponentMenu("NGUI/Internal/Spring Panel")]
[RequireComponent(typeof(UIPanel))]
public class SpringPanel : MonoBehaviour
{
	internal sealed class 三世丌丌丛不丄专丅 : MulticastDelegate
	{

		public 三世丌丌丛不丄专丅(object 万东丕丁不丆丟丌一, IntPtr 丆不丕丝丆丏丄上丟) { }

		public override IAsyncResult BeginInvoke(AsyncCallback 东七下丆且丗东丏丞, object 万东丕丁不丆丟丌一) { }

		public override void EndInvoke(IAsyncResult 丛丁丐丈不下丑丈丈) { }

		public override void Invoke() { }

	}

	public static SpringPanel current; //Field offset: 0x0
	public Vector3 target; //Field offset: 0x20
	public float strength; //Field offset: 0x2C
	public 三世丌丌丛不丄专丅 onFinished; //Field offset: 0x30
	protected UIPanel 专丟不丆一七专丛东; //Field offset: 0x38
	protected Transform 七三业专丙丄丝上丈; //Field offset: 0x40
	protected UIScrollView 丁丒丟丝一丄一七丁; //Field offset: 0x48
	protected bool 丐业且丂丂丗丌下三; //Field offset: 0x50
	public float lerpFactor; //Field offset: 0x54
	private Vector3 丝丈丒丑丕丕世三上; //Field offset: 0x58

	public SpringPanel() { }

	public static SpringPanel Begin(GameObject 丂丄丝丂业一丝丆丟, Vector3 丌丅与丙丈三丟不三, float 专且下业丞丟丝且丛) { }

	public static SpringPanel BeginExtended(GameObject 丂丄丝丂业一丝丆丟, Vector3 丌丅与丙丈三丟不三, float 专且下业丞丟丝且丛) { }

	private void OnEnable() { }

	private void Start() { }

	private void Update() { }

	protected Vector3 丁丌业丑丐丐且世丑(Vector3 且丆丑不丄且丂东与, Vector3 丌丆丆丘丞丁一丘且, float 专且下业丞丟丝且丛) { }

	protected override void 丈丕丌丅上与世三丂() { }

}
