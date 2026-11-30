namespace Edelweiss.DecalSystem;

public abstract class Decals : GenericDecals<Decals, DecalProjectorBase, DecalsMesh>
{
	private List<DecalsMeshRenderer> m_DecalsMeshRenderers; //Field offset: 0x78

	public virtual bool CastShadows
	{
		 get { } //Length: 116
		 set { } //Length: 328
	}

	public DecalsMeshRenderer[] DecalsMeshRenderers
	{
		 get { } //Length: 68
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

	public virtual bool UseLightProbes
	{
		 get { } //Length: 116
		 set { } //Length: 328
	}

	protected Decals() { }

	protected abstract DecalsMeshRenderer AddDecalsMeshRendererComponentToGameObject(GameObject a_GameObject) { }

	protected virtual void ApplyMaterialToMeshRenderers() { }

	private void ApplyToDecalsMeshRenderer(DecalsMeshRenderer a_DecalsMeshRenderer, DecalsMesh a_DecalsMesh, GenericDecalProjectorBase a_FirstProjector, GenericDecalProjectorBase a_LastProjector) { }

	private void ApplyToDecalsMeshRenderer(DecalsMeshRenderer a_DecalsMeshRenderer, DecalsMesh a_DecalsMesh) { }

	private static void CopyListRangeToArray(ref T[] a_Array, List<T> a_List, int a_LowerListIndex, int a_UpperListIndex) { }

	public virtual bool get_CastShadows() { }

	public DecalsMeshRenderer[] get_DecalsMeshRenderers() { }

	public virtual Transform get_LightProbeAnchor() { }

	public virtual bool get_ReceiveShadows() { }

	public virtual bool get_UseLightProbes() { }

	public virtual void InitializeDecalsMeshRenderers() { }

	public bool IsDecalsMeshRenderer(MeshRenderer a_MeshRenderer) { }

	private Mesh MeshOfDecalsMeshRenderer(DecalsMeshRenderer a_DecalsMeshRenderer) { }

	public virtual void OnEnable() { }

	public virtual void OptimizeDecalsMeshes() { }

	private void PopDecalsMeshRenderer() { }

	private void PushDecalsMeshRenderer() { }

	public virtual void set_CastShadows(bool value) { }

	public virtual void set_LightProbeAnchor(Transform value) { }

	public virtual void set_ReceiveShadows(bool value) { }

	public virtual void set_UseLightProbes(bool value) { }

	public void UpdateDecalsMeshes(DecalsMesh a_DecalsMesh) { }

}
