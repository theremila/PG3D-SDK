//Type is in global namespace

internal sealed class TransformByRatio : PGBehaviour
{
	private struct RatioSettings
	{
		public 丘丑丘万丟万丂丏丘 aspectRatio; //Field offset: 0x0
		public Vector3 position; //Field offset: 0x4

	}

	[CompilerGenerated]
	private sealed class 丆下丛业丐业东丑丐
	{
		public 丘丑丘万丟万丂丏丘 ratio; //Field offset: 0x10

		public 丆下丛业丐业东丑丐() { }

		internal bool 丈丝丂丟下丂一丄专(RatioSettings x) { }

		internal bool 丑三丗七东丟丝上丈(RatioSettings x) { }

	}

	[SerializeField]
	private List<RatioSettings> _settings; //Field offset: 0x50

	public TransformByRatio() { }

	private void OnEnable() { }

}
