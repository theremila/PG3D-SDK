//Type is in global namespace

internal sealed class TransformByRatio : PGBehaviour
{
	private struct RatioSettings
	{
		public 丁丞丗丐丟丛丂丅丟 aspectRatio; //Field offset: 0x0
		public Vector3 position; //Field offset: 0x4

	}

	[CompilerGenerated]
	private sealed class 丞丟且丑与丂丐丈丅
	{
		public 丁丞丗丐丟丛丂丅丟 ratio; //Field offset: 0x10

		public 丞丟且丑与丂丐丈丅() { }

		internal bool 万丄三不丕下丛丏不(RatioSettings x) { }

		internal bool 上丗丒丌丟丐丝丁丁(RatioSettings x) { }

	}

	[SerializeField]
	private List<RatioSettings> _settings; //Field offset: 0x50

	public TransformByRatio() { }

	private void OnEnable() { }

}
