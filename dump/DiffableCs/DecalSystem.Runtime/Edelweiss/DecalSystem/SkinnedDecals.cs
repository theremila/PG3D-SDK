namespace Edelweiss.DecalSystem;

public abstract class SkinnedDecals : GenericDecals<SkinnedDecals, SkinnedDecalProjectorBase, SkinnedDecalsMesh>
{
	private List<SkinnedDecalsMeshRenderer> m_SkinnedDecalsMeshRenderers; //Field offset: 0x78

	public virtual bool CastShadows
	{
		 get { } //Length: 116
		 set { } //Length: 328
	}

	public virtual Transform LightProbeAnchor
	{
		 get { } //Length: 116
		 set { } //Length: 327
	}

	public virtual bool ReceiveShadows
	{
		 get { } //Length: 116
		 set { } //Length: 328
	}

	public SkinnedDecalsMeshRenderer[] SkinnedDecalsMeshRenderers
	{
		 get { } //Length: 68
	}

	public virtual bool UseLightProbes
	{
		 get { } //Length: 116
		 set { } //Length: 328
	}

	protected SkinnedDecals() { }

	protected abstract SkinnedDecalsMeshRenderer AddSkinnedDecalsMeshRendererComponentToGameObject(GameObject a_GameObject) { }

	protected virtual void ApplyMaterialToMeshRenderers() { }

	private void ApplyToSkinnedDecalsMeshRenderer(SkinnedDecalsMeshRenderer a_SkinnedDecalsMeshRenderer, SkinnedDecalsMesh a_SkinnedDecalsMesh, GenericDecalProjectorBase a_FirstProjector, GenericDecalProjectorBase a_LastProjector) { }

	private void ApplyToSkinnedDecalsMeshRenderer(SkinnedDecalsMeshRenderer a_SkinnedDecalsMeshRenderer, SkinnedDecalsMesh a_SkinnedDecalsMesh) { }

	private static void CopyListRangeToArray(ref T[] a_Array, List<T> a_List, int a_LowerListIndex, int a_UpperListIndex) { }

	public virtual bool get_CastShadows() { }

	public virtual Transform get_LightProbeAnchor() { }

	public virtual bool get_ReceiveShadows() { }

	public SkinnedDecalsMeshRenderer[] get_SkinnedDecalsMeshRenderers() { }

	public virtual bool get_UseLightProbes() { }

	public virtual void InitializeDecalsMeshRenderers() { }

	public bool IsSkinnedDecalsMeshRenderer(SkinnedMeshRenderer a_SkinnedMeshRenderer) { }

	private Mesh MeshOfSkinnedDecalsMeshRenderer(SkinnedDecalsMeshRenderer a_SkinnedDecalsMeshRenderer) { }

	public virtual void OnEnable() { }

	public virtual void OptimizeDecalsMeshes() { }

	private void PopSkinnedDecalsMeshRenderer() { }

	private void PushSkinnedDecalsMeshRenderer() { }

	public virtual void set_CastShadows(bool value) { }

	public virtual void set_LightProbeAnchor(Transform value) { }

	public virtual void set_ReceiveShadows(bool value) { }

	public virtual void set_UseLightProbes(bool value) { }

	public void UpdateSkinnedDecalsMeshes(SkinnedDecalsMesh a_SkinnedDecalsMesh) { }

}
