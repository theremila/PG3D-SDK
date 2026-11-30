namespace UnityEngine.AI;

[MovedFrom("UnityEngine")]
[NativeHeader("Modules/AI/Components/OffMeshLink.bindings.h")]
public struct OffMeshLinkData
{
	internal int m_Valid; //Field offset: 0x0
	internal int m_Activated; //Field offset: 0x4
	internal EntityId m_InstanceID; //Field offset: 0x8
	internal OffMeshLinkType m_LinkType; //Field offset: 0xC
	internal Vector3 m_StartPos; //Field offset: 0x10
	internal Vector3 m_EndPos; //Field offset: 0x1C

	public Vector3 endPos
	{
		 get { } //Length: 19
	}

	public OffMeshLinkType linkType
	{
		 get { } //Length: 4
	}

	[Obsolete("offMeshLink has been deprecated. Use 'owner' instead.")]
	public OffMeshLink offMeshLink
	{
		 get { } //Length: 97
	}

	public bool valid
	{
		 get { } //Length: 7
	}

	public Vector3 get_endPos() { }

	public OffMeshLinkType get_linkType() { }

	public OffMeshLink get_offMeshLink() { }

	public bool get_valid() { }

	[FreeFunction("OffMeshLinkScriptBindings::GetOffMeshLinkInternal")]
	private static OffMeshLink GetOffMeshLinkInternal(EntityId instanceID) { }

	private static IntPtr GetOffMeshLinkInternal_Injected(in EntityId instanceID) { }

}
