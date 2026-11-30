//Type is in global namespace

internal sealed class FortFieldObjectParams : MonoBehaviour
{
	[SerializeField]
	internal List<Renderer> objectRenderers; //Field offset: 0x20
	[SerializeField]
	internal Vector3 scaleInFortField; //Field offset: 0x28
	[SerializeField]
	private List<GameObject> disableWhenNotFortField; //Field offset: 0x38

	public FortFieldObjectParams() { }

	private void Start() { }

}
