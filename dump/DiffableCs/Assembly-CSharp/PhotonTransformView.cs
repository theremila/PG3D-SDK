//Type is in global namespace

[AddComponentMenu("Photon Networking/Photon Transform View")]
[RequireComponent(typeof(PhotonView))]
public class PhotonTransformView : MonoBehaviour, 业丅丌万下丞丁丅丅
{
	[SerializeField]
	public PhotonTransformViewPositionModel m_PositionModel; //Field offset: 0x20
	[SerializeField]
	public PhotonTransformViewRotationModel m_RotationModel; //Field offset: 0x28
	[SerializeField]
	public PhotonTransformViewScaleModel m_ScaleModel; //Field offset: 0x30
	private 丞丌丝上丕丑与丆万 丝上丄万七不丗丝专; //Field offset: 0x38
	private 丝丂丗丂丟业三与丕 三丒丈不丁丂丂不丂; //Field offset: 0x40
	private 万丂丆丆三丂丞且东 丄丆丈丕万丝专丗一; //Field offset: 0x48
	private PhotonView 丑世业丐且专丘丗丟; //Field offset: 0x50
	private bool 上丅上丕丈业三丟丅; //Field offset: 0x58
	private bool 上丝七且且七世丕丒; //Field offset: 0x59
	private Transform 一丞且下七三丄丑丒; //Field offset: 0x60

	private Transform 丅世世丐三万世三三
	{
		private get { } //Length: 124
	}

	public PhotonTransformView() { }

	private void Awake() { }

	private void OnEnable() { }

	public override void OnPhotonSerializeView(丙丁丗丛丄丙丒七东 且丗专丅三丗丘一丗, 业且东丕三丁丟与世 丄丞专且世丞丗丘万) { }

	public void SetSynchronizedValues(Vector3 万一丏三丕业三下丙, float 丒丝丌丗丄且世七丙) { }

	private void Update() { }

	private void 丂不且不丝丆丙上丏() { }

	private void 丆丗丁丑丐丂东丒东() { }

	private void 万与丏专上且丐丗丁() { }

	private void 上丑且丕丙丂且丈丐() { }

	private Transform 与丕世且丞丄丝七丗() { }

}
