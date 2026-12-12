namespace UniqueEffects.Outline;

public sealed class OutlineEffectComponent : MonoBehaviour
{
	public Color color; //Field offset: 0x20
	[SerializeField]
	private bool debugLogging; //Field offset: 0x30
	[SerializeField]
	private List<Renderer> renderers; //Field offset: 0x38
	private readonly HashSet<Renderer> 丝丑丞丏丕丕下丕丏; //Field offset: 0x40

	public IReadOnlyCollection<Renderer> 丅丑丂丏丅业世且世
	{
		 get { } //Length: 5
	}

	public OutlineEffectComponent() { }

	public void AddMeshRenderer(SkinnedMeshRenderer 一丝与三丏丄丄丝三) { }

	public void AddMeshRenderer(Renderer 一丝与三丏丄丄丝三) { }

	public void AddMeshRenderer(MeshRenderer 一丝与三丏丄丄丝三) { }

	private void Awake() { }

	public void ClearAllRenderers() { }

	public IReadOnlyCollection<Renderer> get_Renderers() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void OnValidate() { }

	public void RemoveMeshRenderer(MeshRenderer 一丝与三丏丄丄丝三) { }

	public void RemoveMeshRenderer(SkinnedMeshRenderer 一丝与三丏丄丄丝三) { }

	public void RemoveMeshRenderer(Renderer 一丝与三丏丄丄丝三) { }

	public void SetMeshRenderers(IEnumerable<Renderer> 丌下七世丅丙丈专且) { }

	private void 七与专专三丅丈一且(string 丙丂丝上丅且丈丒丙) { }

	private static bool 丗丆世丝丆专丆不丕(Renderer 丌业丕丐三丒丙丕丕) { }

	private static string 世丘七丂丁世丅丆丗(Transform 上世业且丁丝且丆丘) { }

	private void 丘七丗万丐丆七丈丞() { }

}
