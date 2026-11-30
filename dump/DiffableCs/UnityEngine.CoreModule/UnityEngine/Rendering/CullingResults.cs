namespace UnityEngine.Rendering;

[NativeHeader("Runtime/Scripting/ScriptingCommonStructDefinitions.h")]
[NativeHeader("Runtime/Graphics/ScriptableRenderLoop/ScriptableCulling.h")]
[NativeHeader("Runtime/Export/RenderPipeline/ScriptableRenderPipeline.bindings.h")]
public struct CullingResults : IEquatable<CullingResults>
{
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.VFXModule"})]
	internal IntPtr ptr; //Field offset: 0x0
	private CullingAllocationInfo* m_AllocationInfo; //Field offset: 0x8

	public override bool Equals(CullingResults other) { }

	public virtual bool Equals(object obj) { }

	public virtual int GetHashCode() { }

	public static bool op_Equality(CullingResults left, CullingResults right) { }

}
