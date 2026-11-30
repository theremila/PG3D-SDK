//Type is in global namespace

[AddComponentMenu("Photon Networking/Photon Animator View")]
[RequireComponent(typeof(PhotonView))]
[RequireComponent(typeof(Animator))]
public class PhotonAnimatorView : MonoBehaviour, 业丞专与丗丁不丏上
{
	internal class SynchronizedLayer
	{
		public 丅七下丅丈丕不丙上 SynchronizeType; //Field offset: 0x10
		public int LayerIndex; //Field offset: 0x14

		public SynchronizedLayer() { }

	}

	internal class SynchronizedParameter
	{
		public 丗丛丏专世丐丛丏专 Type; //Field offset: 0x10
		public 丅七下丅丈丕不丙上 SynchronizeType; //Field offset: 0x14
		public string Name; //Field offset: 0x18

		public SynchronizedParameter() { }

	}

	[CompilerGenerated]
	private sealed class 丂丂与不丞丑丏七丑
	{
		public int layerIndex; //Field offset: 0x10

		public 丂丂与不丞丑丏七丑() { }

		internal bool 丗万丄且丌世上丒丝(SynchronizedLayer item) { }

	}

	internal enum 丅七下丅丈丕不丙上 : int
	{
		Disabled = 0,
		Discrete = 1,
		Continuous = 2,
	}

	[CompilerGenerated]
	private sealed class 丅丗丏丙业丅万丁丛
	{
		public int layerIndex; //Field offset: 0x10

		public 丅丗丏丙业丅万丁丛() { }

		internal bool 丗不丒三丈丅业上丗(SynchronizedLayer item) { }

	}

	[CompilerGenerated]
	private sealed class 丆丈且丞丁不丄丟丌
	{
		public string name; //Field offset: 0x10

		public 丆丈且丞丁不丄丟丌() { }

		internal bool 与丌丆万丛丕不丙上(SynchronizedParameter item) { }

	}

	[CompilerGenerated]
	private sealed class 上且丌丆丆丁丂三丘
	{
		public string name; //Field offset: 0x10

		public 上且丌丆丆丁丂三丘() { }

		internal bool 丒业与丛万丛丏丛丄(SynchronizedParameter item) { }

	}

	[CompilerGenerated]
	private sealed class 下丅东丕丟丈丁丘丒
	{
		public string name; //Field offset: 0x10

		public 下丅东丕丟丈丁丘丒() { }

		internal bool 丕丂与下上三专专丒(SynchronizedParameter item) { }

	}

	[CompilerGenerated]
	private sealed class 专一丈下东上丛丏丘
	{
		public int layerIndex; //Field offset: 0x10

		public 专一丈下东上丛丏丘() { }

		internal bool 上丆丁丁丁丈丂丆且(SynchronizedLayer item) { }

	}

	internal enum 丗丛丏专世丐丛丏专 : int
	{
		Float = 1,
		Int = 3,
		Bool = 4,
		Trigger = 9,
	}

	private Animator 丆丒下丙丕丘丝丟丐; //Field offset: 0x20
	private 丑不专七世丐丗下丆 上丗丕丄上丒万一丟; //Field offset: 0x28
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
	private Vector3 不丕丐下丞丘七丑丑; //Field offset: 0x48
	private float 丝七专丆丏上丛丐丌; //Field offset: 0x54
	private bool 东丅下不丟世丄丘与; //Field offset: 0x58
	private PhotonView 丈一丏丂丈丗专东上; //Field offset: 0x60
	private List<String> 万七下丐上下东与七; //Field offset: 0x68

	public PhotonAnimatorView() { }

	private void Awake() { }

	public void CacheDiscreteTriggers() { }

	public bool DoesLayerSynchronizeTypeExist(int 三丆丒丗东丏上不且) { }

	public bool DoesParameterSynchronizeTypeExist(string 丐下丄丆丏世丁一一) { }

	public 丅七下丅丈丕不丙上 GetLayerSynchronizeType(int 三丆丒丗东丏上不且) { }

	public 丅七下丅丈丕不丙上 GetParameterSynchronizeType(string 丐下丄丆丏世丁一一) { }

	public List<SynchronizedLayer> GetSynchronizedLayers() { }

	public List<SynchronizedParameter> GetSynchronizedParameters() { }

	public override void OnPhotonSerializeView(万万丐专世丟七丝丏 丁万丟丐与丌丒丒丅, 丙专三丏丌丒业一且 世丐丗丙丙丒丒丏丄) { }

	public void SetLayerSynchronized(int 三丆丒丗东丏上不且, 丅七下丅丈丕不丙上 丐业万丐丒丒丒丝万) { }

	public void SetParameterSynchronized(string 丐下丄丆丏世丁一一, 丗丛丏专世丐丛丏专 专万丁丌且丌万丟丘, 丅七下丅丈丕不丙上 丐业万丐丒丒丒丝万) { }

	private void Update() { }

	private void 万三不丙丄丑丙丌丟() { }

	private void 丈丙丑丂世下丒一与(万万丐专世丟七丝丏 丁万丟丐与丌丒丒丅) { }

	private void 丌丑丛丞七丟丒不丝(万万丐专世丟七丝丏 丁万丟丐与丌丒丒丅) { }

	private void 不丅丗万丑丆三丕丏(万万丐专世丟七丝丏 丁万丟丐与丌丒丒丅) { }

	private void 专业丕丑丅丏丒上万() { }

	private void 丗世丛丈丂三丁丙丐(万万丐专世丟七丝丏 丁万丟丐与丌丒丒丅) { }

}
