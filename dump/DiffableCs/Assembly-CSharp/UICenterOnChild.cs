//Type is in global namespace

[AddComponentMenu("NGUI/Interaction/Center Scroll View on Child")]
public class UICenterOnChild : MonoBehaviour
{
	internal sealed class 丑丏下丌上丐丏上东 : MulticastDelegate
	{

		public 丑丏下丌上丐丏上东(object 万东丕丁不丆丟丌一, IntPtr 丆不丕丝丆丏丄上丟) { }

		public override IAsyncResult BeginInvoke(GameObject 七丝下上丟丟丂万丐, AsyncCallback 东七下丆且丗东丏丞, object 万东丕丁不丆丟丌一) { }

		public override void EndInvoke(IAsyncResult 丛丁丐丈不下丑丈丈) { }

		public override void Invoke(GameObject 七丝下上丟丟丂万丐) { }

	}

	public float springStrength; //Field offset: 0x20
	public float nextPageThreshold; //Field offset: 0x24
	public 三世丌丌丛不丄专丅 onFinished; //Field offset: 0x28
	public 丑丏下丌上丐丏上东 onCenter; //Field offset: 0x30
	private UIScrollView 丑丝丗业与丕丗七丄; //Field offset: 0x38
	private GameObject 丏丙丝业万丑丘东丛; //Field offset: 0x40
	public bool wrap; //Field offset: 0x48

	public GameObject 七丝下上丟丟丂万丐
	{
		 get { } //Length: 5
	}

	public UICenterOnChild() { }

	public void CenterOn(Transform 上世业且丁丝且丆丘) { }

	public void CenterOnInstant(Transform 上世业且丁丝且丆丘) { }

	public void CenterOnNext() { }

	public void CenterOnPrev() { }

	public GameObject get_centeredObject() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void OnValidate() { }

	[ContextMenu("Execute")]
	public void Recenter() { }

	private void Start() { }

	private void 且三丞丆东丈丄丑丟(Transform 上世业且丁丝且丆丘, Vector3 不与丂丘丄丐丟丄丈) { }

	private void 且丒不不丞丈世丞丄() { }

	private void 丕丝丆丞丂丟丟三下(Transform 上世业且丁丝且丆丘, Vector3 不与丂丘丄丐丟丄丈) { }

}
