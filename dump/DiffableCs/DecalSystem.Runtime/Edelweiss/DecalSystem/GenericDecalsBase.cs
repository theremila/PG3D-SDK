namespace Edelweiss.DecalSystem;

public abstract class GenericDecalsBase : MonoBehaviour
{
	public const int c_MaximumVertexCount; //Field offset: 0x0
	private Transform m_CachedTransform; //Field offset: 0x20
	[SerializeField]
	private Material m_Material; //Field offset: 0x28
	private GenericDecalsMeshBase m_LinkedDecalsMesh; //Field offset: 0x30
	[SerializeField]
	private ProjectionMode m_ProjectionMode; //Field offset: 0x38
	[SerializeField]
	private UVMode m_UVMode; //Field offset: 0x3C
	[SerializeField]
	private UV2Mode m_UV2Mode; //Field offset: 0x40
	[SerializeField]
	private NormalsMode m_NormalsMode; //Field offset: 0x44
	[SerializeField]
	private TangentsMode m_TangentsMode; //Field offset: 0x48
	[SerializeField]
	private bool m_AffectSameLODOnly; //Field offset: 0x4C
	[SerializeField]
	private LightmapUpdateMode m_LightmapUpdateMode; //Field offset: 0x50
	public UVRectangle[] uvRectangles; //Field offset: 0x58
	public UVRectangle[] uv2Rectangles; //Field offset: 0x60
	[SerializeField]
	private bool m_AreDecalsMeshesOptimized; //Field offset: 0x68
	[SerializeField]
	private string m_MeshAssetFolder; //Field offset: 0x70

	public bool AffectSameLODOnly
	{
		 get { } //Length: 5
		 set { } //Length: 162
	}

	public bool AreDecalsMeshesOptimized
	{
		 get { } //Length: 5
	}

	public Transform CachedTransform
	{
		 get { } //Length: 124
	}

	public abstract bool CastShadows
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public Material CurrentMaterial
	{
		 get { } //Length: 5
		 set { } //Length: 50
	}

	public NormalsMode CurrentNormalsMode
	{
		 get { } //Length: 4
		 set { } //Length: 173
	}

	public ProjectionMode CurrentProjectionMode
	{
		 get { } //Length: 4
		 set { } //Length: 259
	}

	public TangentsMode CurrentTangentsMode
	{
		 get { } //Length: 4
		 set { } //Length: 173
	}

	public UV2Mode CurrentUV2Mode
	{
		 get { } //Length: 4
		 set { } //Length: 173
	}

	public UVMode CurrentUVMode
	{
		 get { } //Length: 4
		 set { } //Length: 173
	}

	public bool IsLinkedWithADecalsMesh
	{
		 get { } //Length: 9
	}

	public LightmapUpdateMode LightmapUpdateMode
	{
		 get { } //Length: 4
		 set { } //Length: 161
	}

	public abstract Transform LightProbeAnchor
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public internal GenericDecalsMeshBase LinkedDecalsMesh
	{
		 get { } //Length: 5
		internal set { } //Length: 13
	}

	public string MeshAssetFolder
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	public abstract bool ReceiveShadows
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public abstract bool UseLightProbes
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	protected GenericDecalsBase() { }

	protected abstract void ApplyMaterialToMeshRenderers() { }

	public bool get_AffectSameLODOnly() { }

	public bool get_AreDecalsMeshesOptimized() { }

	public Transform get_CachedTransform() { }

	public abstract bool get_CastShadows() { }

	public Material get_CurrentMaterial() { }

	public NormalsMode get_CurrentNormalsMode() { }

	public ProjectionMode get_CurrentProjectionMode() { }

	public TangentsMode get_CurrentTangentsMode() { }

	public UV2Mode get_CurrentUV2Mode() { }

	public UVMode get_CurrentUVMode() { }

	public bool get_IsLinkedWithADecalsMesh() { }

	public LightmapUpdateMode get_LightmapUpdateMode() { }

	public abstract Transform get_LightProbeAnchor() { }

	public GenericDecalsMeshBase get_LinkedDecalsMesh() { }

	public string get_MeshAssetFolder() { }

	public abstract bool get_ReceiveShadows() { }

	public abstract bool get_UseLightProbes() { }

	public abstract void InitializeDecalsMeshRenderers() { }

	public abstract void OnEnable() { }

	public override void OptimizeDecalsMeshes() { }

	public void set_AffectSameLODOnly(bool value) { }

	public abstract void set_CastShadows(bool value) { }

	public void set_CurrentMaterial(Material value) { }

	public void set_CurrentNormalsMode(NormalsMode value) { }

	public void set_CurrentProjectionMode(ProjectionMode value) { }

	public void set_CurrentTangentsMode(TangentsMode value) { }

	public void set_CurrentUV2Mode(UV2Mode value) { }

	public void set_CurrentUVMode(UVMode value) { }

	public void set_LightmapUpdateMode(LightmapUpdateMode value) { }

	public abstract void set_LightProbeAnchor(Transform value) { }

	internal void set_LinkedDecalsMesh(GenericDecalsMeshBase value) { }

	public void set_MeshAssetFolder(string value) { }

	public abstract void set_ReceiveShadows(bool value) { }

	public abstract void set_UseLightProbes(bool value) { }

	public void SetDecalsMeshesAreNotOptimized() { }

}
