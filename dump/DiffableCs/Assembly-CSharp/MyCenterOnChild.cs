//Type is in global namespace

[AddComponentMenu("NGUI/Interaction/My Center Scroll View on Child")]
public class MyCenterOnChild : MonoBehaviour
{
	[CompilerGenerated]
	private Action<GameObject> 万丅与丙上丗丈丞丄; //Field offset: 0x20
	public bool endlessScroll; //Field offset: 0x28
	private GameObject 丐不不丑七丛丒专丈; //Field offset: 0x30
	private UIScrollView 丆丏丗不丝三丙丈不; //Field offset: 0x38
	public float nextPageThreshold; //Field offset: 0x40
	public 丟丄三世且丅丏且万 onFinished; //Field offset: 0x48
	public 世丂丟丁一丝丘上且 onCenter; //Field offset: 0x50
	public float springStrength; //Field offset: 0x58

	internal event Action<GameObject> 万丅与丙上丗丈丞丄
	{
		[CompilerGenerated]
		internal add { } //Length: 172
		[CompilerGenerated]
		internal remove { } //Length: 172
	}

	public GameObject 丅丐上上东业丏丒丞
	{
		 get { } //Length: 5
	}

	public MyCenterOnChild() { }

	public bool CanCenterOnNext() { }

	public bool CanCenterOnPrev() { }

	public void CenterOn(Transform 下丑丞丛丛丏世丐丆) { }

	public void CenterOnInstant(Transform 下丑丞丛丛丏世丐丆) { }

	public void CenterOnNext() { }

	public void CenterOnPrev() { }

	public GameObject get_centeredObject() { }

	private void OnEnable() { }

	private void OnValidate() { }

	public void Recenter(bool 丒丝上丌丌东丞万万 = false) { }

	[CompilerGenerated]
	internal void 丄不丄业三丂万丄丈(Action<GameObject> 丞丟丟上七丗不下丐) { }

	private void 不丝七丄与丌丌业丗(Transform 下丑丞丛丛丏世丐丆, Vector3 丒丗丏丅丙丞丆丟世) { }

	private void 丕丄丄世丑专下上业() { }

	private void 业与丄丝丂丑丈业万(Transform 下丑丞丛丛丏世丐丆, Vector3 丒丗丏丅丙丞丆丟世) { }

	[CompilerGenerated]
	internal void 东下且丂丌丗不不丌(Action<GameObject> 丞丟丟上七丗不下丐) { }

}
