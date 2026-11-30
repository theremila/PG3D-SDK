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

	private List<Vector3> 世丂丞丒丆三丗丏丙; //Field offset: 0x50
	[SerializeField]
	private List<NodePoint> _nodePoint; //Field offset: 0x58
	private float 下丕丒不丂万丕且丗; //Field offset: 0x60
	private int 丏丕丒丌且丏丞丕一; //Field offset: 0x64
	private List<Vector3> 世丏且上丌丒丟东丞; //Field offset: 0x68

	public PatrolModifierMoveToPoints() { }

	private void Update() { }

	internal void 丄丕丒三七丟丑丙不(List<Vector3> 丆丂丅上丘丅丗万东) { }

	internal virtual Vector3 万专丑不丅东东丘丄() { }

	internal List<Vector3> 丘丟丁世丘三丙东丘() { }

	internal virtual void 丛丌丒丄下丏丆丘丞() { }

	internal virtual bool 丝丈且丑丞丈七东丗(Vector3 丙丂丆丞丕丏丘丐丑) { }

	internal virtual bool 丝世丅丕一上且丞丑() { }

}
