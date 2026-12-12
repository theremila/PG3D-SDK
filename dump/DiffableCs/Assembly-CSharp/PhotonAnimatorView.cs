//Type is in global namespace

[AddComponentMenu("Photon Networking/Photon Animator View")]
[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(PhotonView))]
public class PhotonAnimatorView : MonoBehaviour, 业丅丌万下丞丁丅丅
{
	internal class SynchronizedLayer
	{
		public 丗丁东与丈丘丘丏丝 SynchronizeType; //Field offset: 0x10
		public int LayerIndex; //Field offset: 0x14

		public SynchronizedLayer() { }

	}

	internal class SynchronizedParameter
	{
		public 万丙丞丏丞丗丑上丈 Type; //Field offset: 0x10
		public 丗丁东与丈丘丘丏丝 SynchronizeType; //Field offset: 0x14
		public string Name; //Field offset: 0x18

		public SynchronizedParameter() { }

	}

	internal enum 万丙丞丏丞丗丑上丈 : int
	{
		Float = 1,
		Int = 3,
		Bool = 4,
		Trigger = 9,
	}

	[CompilerGenerated]
	private sealed class 丌丙丌丌丄业丛丞丕
	{
		public int layerIndex; //Field offset: 0x10

		public 丌丙丌丌丄业丛丞丕() { }

		internal bool 丗丛丁上万丏丗世丐(SynchronizedLayer item) { }

	}

	[CompilerGenerated]
	private sealed class 丏下不与与丝丄丌万
	{
		public string name; //Field offset: 0x10

		public 丏下不与与丝丄丌万() { }

		internal bool 七丑丆东丕丅七丙上(SynchronizedParameter item) { }

	}

	internal enum 丗丁东与丈丘丘丏丝 : int
	{
		Disabled = 0,
		Discrete = 1,
		Continuous = 2,
	}

	[CompilerGenerated]
	private sealed class 丗丅一万一上七丐专
	{
		public string name; //Field offset: 0x10

		public 丗丅一万一上七丐专() { }

		internal bool 一丌三丁丄丗丆世丐(SynchronizedParameter item) { }

	}

	[CompilerGenerated]
	private sealed class 丘且万上丂丘万丐丛
	{
		public string name; //Field offset: 0x10

		public 丘且万上丂丘万丐丛() { }

		internal bool 丄丆丝丅与一东上丁(SynchronizedParameter item) { }

	}

	[CompilerGenerated]
	private sealed class 业丐丅上丂丙丁丈三
	{
		public int layerIndex; //Field offset: 0x10

		public 业丐丅上丂丙丁丈三() { }

		internal bool 丛丂丗不丆丐下丟丝(SynchronizedLayer item) { }

	}

	[CompilerGenerated]
	private sealed class 业丟丐世万丌一下丑
	{
		public int layerIndex; //Field offset: 0x10

		public 业丟丐世万丌一下丑() { }

		internal bool 丕丁丘下且丁下丆丕(SynchronizedLayer item) { }

	}

	private Animator 三丝丌丆不专上丟丈; //Field offset: 0x20
	private 丑且丞三专丙丟一万 与丟东丏丂三且七丞; //Field offset: 0x28
	[HideInInspector]
	[SerializeField]
	private bool ShowLayerWeightsInspector; //Field offset: 0x30
	[HideInInspector]
	[SerializeField]
	private bool ShowParameterInspector; //Field offset: 0x31
	[HideInInspector]
	[SerializeField]
	private List<SynchronizedParameter> m_SynchronizeParameters; //Field offset: 0x38
	[HideInInspector]
	[SerializeField]
	private List<SynchronizedLayer> m_SynchronizeLayers; //Field offset: 0x40
	private Vector3 上专丝丏三上丕丑丁; //Field offset: 0x48
	private float 丛丌丕丗丈丂一与丁; //Field offset: 0x54
	private bool 一丄七丒丘丄丁万丑; //Field offset: 0x58
	private PhotonView 丑世业丐且专丘丗丟; //Field offset: 0x60
	private List<String> 丘丞下丌世丌且丄丏; //Field offset: 0x68

	public PhotonAnimatorView() { }

	private void Awake() { }

	public void CacheDiscreteTriggers() { }

	public bool DoesLayerSynchronizeTypeExist(int 丘丁不东丐世世上丁) { }

	public bool DoesParameterSynchronizeTypeExist(string 丞七专万丞丐一三丒) { }

	public 丗丁东与丈丘丘丏丝 GetLayerSynchronizeType(int 丘丁不东丐世世上丁) { }

	public 丗丁东与丈丘丘丏丝 GetParameterSynchronizeType(string 丞七专万丞丐一三丒) { }

	public List<SynchronizedLayer> GetSynchronizedLayers() { }

	public List<SynchronizedParameter> GetSynchronizedParameters() { }

	public override void OnPhotonSerializeView(丙丁丗丛丄丙丒七东 且丗专丅三丗丘一丗, 业且东丕三丁丟与世 丄丞专且世丞丗丘万) { }

	public void SetLayerSynchronized(int 丘丁不东丐世世上丁, 丗丁东与丈丘丘丏丝 万三丘丆与丛丒万三) { }

	public void SetParameterSynchronized(string 丞七专万丞丐一三丒, 万丙丞丏丞丗丑上丈 丐丄丈业丆七丆不丕, 丗丁东与丈丘丘丏丝 万三丘丆与丛丒万三) { }

	private void Update() { }

	private void 丂丙七丆业丘丂丄上(丙丁丗丛丄丙丒七东 且丗专丅三丗丘一丗) { }

	private void 丆一世丑丄丌与万丒(丙丁丗丛丄丙丒七东 且丗专丅三丗丘一丗) { }

	private void 丆专万三与专丝且丝() { }

	private void 丒丏丅丐丆上一与上(丙丁丗丛丄丙丒七东 且丗专丅三丗丘一丗) { }

	private void 世七丆丙三丒丅世万() { }

	private void 丛丅丅丟下丗丂丈丒(丙丁丗丛丄丙丒七东 且丗专丅三丗丘一丗) { }

}
