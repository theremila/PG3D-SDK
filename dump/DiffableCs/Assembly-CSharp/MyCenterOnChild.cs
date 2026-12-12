//Type is in global namespace

[AddComponentMenu("NGUI/Interaction/My Center Scroll View on Child")]
public class MyCenterOnChild : MonoBehaviour
{
	[CompilerGenerated]
	private Action<GameObject> 丕丞丞丈下东丐丂丁; //Field offset: 0x20
	public bool endlessScroll; //Field offset: 0x28
	private GameObject 丏丙丝业万丑丘东丛; //Field offset: 0x30
	private UIScrollView 丑丝丗业与丕丗七丄; //Field offset: 0x38
	public float nextPageThreshold; //Field offset: 0x40
	public 三世丌丌丛不丄专丅 onFinished; //Field offset: 0x48
	public 丑丏下丌上丐丏上东 onCenter; //Field offset: 0x50
	public float springStrength; //Field offset: 0x58

	internal event Action<GameObject> 丕丞丞丈下东丐丂丁
	{
		[CompilerGenerated]
		internal add { } //Length: 172
		[CompilerGenerated]
		internal remove { } //Length: 172
	}

	public GameObject 七丝下上丟丟丂万丐
	{
		 get { } //Length: 5
	}

	public MyCenterOnChild() { }

	public bool CanCenterOnNext() { }

	public bool CanCenterOnPrev() { }

	public void CenterOn(Transform 上世业且丁丝且丆丘) { }

	public void CenterOnInstant(Transform 上世业且丁丝且丆丘) { }

	public void CenterOnNext() { }

	public void CenterOnPrev() { }

	public GameObject get_centeredObject() { }

	private void OnEnable() { }

	private void OnValidate() { }

	public void Recenter(bool 丐丆丗下丙世东业丅 = false) { }

	private void 且三丞丆东丈丄丑丟(Transform 上世业且丁丝且丆丘, Vector3 不与丂丘丄丐丟丄丈) { }

	private void 且丒不不丞丈世丞丄() { }

	private void 丕丝丆丞丂丟丟三下(Transform 上世业且丁丝且丆丘, Vector3 不与丂丘丄丐丟丄丈) { }

	[CompilerGenerated]
	internal void 世三丆丟东专世一丞(Action<GameObject> 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	internal void 世世丝一丑丌丌丙丂(Action<GameObject> 丞丟丙丅下万丒丙七) { }

}
