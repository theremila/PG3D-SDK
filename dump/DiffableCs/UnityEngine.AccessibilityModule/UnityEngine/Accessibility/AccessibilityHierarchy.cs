namespace UnityEngine.Accessibility;

public class AccessibilityHierarchy
{
	private readonly IDictionary<Int32, AccessibilityNode> m_Nodes; //Field offset: 0x10
	private List<AccessibilityNode> m_RootNodes; //Field offset: 0x18

	public IReadOnlyList<AccessibilityNode> rootNodes
	{
		 get { } //Length: 5
	}

	[CompilerGenerated]
	internal static AccessibilityNode <TryGetNodeAt>g__FindNodeContainingPoint|16_0(IList<AccessibilityNode> nodes, Vector2 pos) { }

	internal void AllocateNative() { }

	internal void FreeNative() { }

	public IReadOnlyList<AccessibilityNode> get_rootNodes() { }

	public void RefreshNodeFrames() { }

	public bool TryGetNode(int id, out AccessibilityNode node) { }

	public bool TryGetNodeAt(float horizontalPosition, float verticalPosition, out AccessibilityNode node) { }

}
