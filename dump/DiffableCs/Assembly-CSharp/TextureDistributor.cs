//Type is in global namespace

[RequireComponent(typeof(UITexture))]
public class TextureDistributor : MonoBehaviour
{
	[SerializeField]
	[Tooltip("The list of UI Textures that should receive the source texture.")]
	private List<UITexture> targets; //Field offset: 0x20
	[SerializeField]
	[Tooltip("If true, it will update the targets immediately on Start.")]
	private bool updateOnStart; //Field offset: 0x28
	private UITexture 丕丁与丘丅丙且丙丘; //Field offset: 0x30

	public TextureDistributor() { }

	private void Awake() { }

	public void Distribute() { }

	private void Start() { }

	public void UpdateTexture(Texture 丅丕且丑且万丅丟丈) { }

}
