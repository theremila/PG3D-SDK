//Type is in global namespace

internal sealed class PatrolModifierMoveToPoints : PatrolModifierController
{
	private struct NodePoint
	{
		public Vector3 startPoint; //Field offset: 0x0
		public Vector3 endPoint; //Field offset: 0xC
		public float distance; //Field offset: 0x18
		public float lastDistance; //Field offset: 0x1C

	}

	private List<Vector3> 不丆丗丄丈丙上丞业; //Field offset: 0x50
	[SerializeField]
	private List<NodePoint> _nodePoint; //Field offset: 0x58
	private float 丑丗业丒上下丟不丙; //Field offset: 0x60
	private int 丘丁上东丅丙下世丌; //Field offset: 0x64
	private List<Vector3> 丕丑丆丝丞世丞丕丞; //Field offset: 0x68

	public PatrolModifierMoveToPoints() { }

	private void Update() { }

	internal virtual bool 丁丒上下且丒丆三丈(Vector3 丟丞丐丘万丘丟丒丅) { }

	internal virtual void 丅丙丒下世一一丙丏() { }

	internal void 上丂一丈丈丐下丆丟(List<Vector3> 业丘丝丕丘上且上丄) { }

	internal List<Vector3> 丌世丑丞不丑丗丘丒() { }

	internal virtual Vector3 与一丟丂业丅丁丆专() { }

	internal virtual bool 丕丟丘丞专丅丆丘丈() { }

}
