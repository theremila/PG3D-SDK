namespace Edelweiss.DecalSystem;

public abstract class GenericDecalProjectorBaseComponent : MonoBehaviour
{
	private Transform m_CachedTransform; //Field offset: 0x20
	public LayerMask affectedLayers; //Field offset: 0x28
	public bool affectInactiveRenderers; //Field offset: 0x2C
	public bool affectOtherDecals; //Field offset: 0x2D
	public float cullingAngle; //Field offset: 0x30
	public float meshOffset; //Field offset: 0x34
	public int uv1RectangleIndex; //Field offset: 0x38
	public int uv2RectangleIndex; //Field offset: 0x3C

	public Transform CachedTransform
	{
		 get { } //Length: 124
	}

	protected GenericDecalProjectorBaseComponent() { }

	public Transform get_CachedTransform() { }

	public GenericDecalsBase GetDecalsBase() { }

	private void OnEnable() { }

	public Matrix4x4 ProjectorToWorldMatrix() { }

	private Matrix4x4 UnscaledLocalToWorldMatrix() { }

	public Bounds WorldBounds() { }

}
