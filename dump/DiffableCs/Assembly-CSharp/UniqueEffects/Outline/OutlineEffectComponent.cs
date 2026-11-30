namespace UniqueEffects.Outline;

public sealed class OutlineEffectComponent : MonoBehaviour
{
	public Color color; //Field offset: 0x20
	[SerializeField]
	private bool debugLogging; //Field offset: 0x30
	[SerializeField]
	private List<Renderer> renderers; //Field offset: 0x38
	private readonly HashSet<Renderer> 丏世七丙世丈七与业; //Field offset: 0x40

	public IReadOnlyCollection<Renderer> 下世丄七丐丆丏专丙
	{
		 get { } //Length: 5
	}

	public OutlineEffectComponent() { }

	public void AddMeshRenderer(SkinnedMeshRenderer 丏且下丐丌万丐世东) { }

	public void AddMeshRenderer(Renderer 丏且下丐丌万丐世东) { }

	public void AddMeshRenderer(MeshRenderer 丏且下丐丌万丐世东) { }

	private void Awake() { }

	public void ClearAllRenderers() { }

	public IReadOnlyCollection<Renderer> get_Renderers() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void OnValidate() { }

	public void RemoveMeshRenderer(MeshRenderer 丏且下丐丌万丐世东) { }

	public void RemoveMeshRenderer(SkinnedMeshRenderer 丏且下丐丌万丐世东) { }

	public void RemoveMeshRenderer(Renderer 丏且下丐丌万丐世东) { }

	public void SetMeshRenderers(IEnumerable<Renderer> 万一丟东丄东一丞丁) { }

	private static string 丅与丗世且与丁丘丄(Transform 下丑丞丛丛丏世丐丆) { }

	private static bool 丐丏丞三丘一上丐丂(Renderer 丂且上丘业上不丌丟) { }

	private void 丒世世丗世七丏万丏(string 七不丕丏丈丟丑丅丘) { }

	private void 丞丟丄不与七丐丈丆() { }

}
