namespace TagSystem;

public class TagSpecificComponent : MonoBehaviour, 业丞丘丆丆丑东丟丐
{
	internal enum ActionType : int
	{
		None = 0,
		EnabledOnMath = 1,
		EnableIfMatch = 2,
		DisableIfMatch = 3,
	}

	internal struct TagAndAction
	{
		[SerializeField]
		public List<String> Tags; //Field offset: 0x0
		[SerializeField]
		public 三丈不七丂丗东上业 CompareMethod; //Field offset: 0x8
		[SerializeField]
		public ActionType Action; //Field offset: 0xC

		public 下丏丘丌丑东丞丅东 且与且丛东丘丂丞丝() { }

	}

	[SerializeField]
	private List<TagAndAction> _actions; //Field offset: 0x20
	[SerializeField]
	public bool _stopAtAnyActionPassed; //Field offset: 0x28
	private 下丏丘丌丑东丞丅东 上东丑丁与一丂丐丝; //Field offset: 0x30

	public TagSpecificComponent() { }

	public override void SetupTag(下丏丘丌丑东丞丅东 七东下下丞丁丆上业) { }

	public override void SetupTag(丌丈丞丝上东丟丁专 世丑丞丄一与丞业专) { }

	private void 丆丁丙下万丛且丟一() { }

	private void 上丗丐丏丘三东东七() { }

	private void 丘东东不丅丂与丐丌(丆一一业丆丙世丞七 丐丙东丞丛丛丘丁丈) { }

	private void 丞不丌丗三与丌世丛() { }

}
