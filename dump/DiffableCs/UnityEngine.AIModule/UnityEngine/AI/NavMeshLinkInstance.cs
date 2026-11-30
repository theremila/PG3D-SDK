namespace UnityEngine.AI;

public struct NavMeshLinkInstance
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private int <id>k__BackingField; //Field offset: 0x0

	internal int id
	{
		[CompilerGenerated]
		[IsReadOnly]
		internal get { } //Length: 3
		[CompilerGenerated]
		internal set { } //Length: 3
	}

	[Obsolete("owner has been deprecated. Use NavMesh.GetLinkOwner() and NavMesh.SetLinkOwner() instead.")]
	public object owner
	{
		 set { } //Length: 235
	}

	[Obsolete("valid has been deprecated. Use NavMesh.IsLinkValid() instead.")]
	public bool valid
	{
		 get { } //Length: 49
	}

	[CompilerGenerated]
	[IsReadOnly]
	internal int get_id() { }

	public bool get_valid() { }

	[Obsolete("Remove() has been deprecated. Use NavMesh.RemoveLink() instead.")]
	public void Remove() { }

	[CompilerGenerated]
	internal void set_id(int value) { }

	public void set_owner(object value) { }

}
