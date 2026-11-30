//Type is in global namespace

[AddComponentMenu("NGUI/Internal/Snapshot Point")]
[ExecuteInEditMode]
public class UISnapshotPoint : MonoBehaviour
{
	public bool isOrthographic; //Field offset: 0x20
	public float nearClip; //Field offset: 0x24
	public float farClip; //Field offset: 0x28
	[Range(10, 80)]
	public int fieldOfView; //Field offset: 0x2C
	public float orthoSize; //Field offset: 0x30
	public Texture2D thumbnail; //Field offset: 0x38

	public UISnapshotPoint() { }

	private void Start() { }

}
