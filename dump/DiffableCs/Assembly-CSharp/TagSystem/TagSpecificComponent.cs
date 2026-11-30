namespace TagSystem;

public class TagSpecificComponent : MonoBehaviour, 与丑不丛不丄丗世丕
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
		public 且丘世丑下丐世丒丝 CompareMethod; //Field offset: 0x8
		[SerializeField]
		public ActionType Action; //Field offset: 0xC

		public 且丏丕上丗丝下三丞 不万不丟丅三上丏与() { }

	}

	[SerializeField]
	private List<TagAndAction> _actions; //Field offset: 0x20
	[SerializeField]
	public bool _stopAtAnyActionPassed; //Field offset: 0x28
	private 且丏丕上丗丝下三丞 丟东七上丁与且丆万; //Field offset: 0x30

	public TagSpecificComponent() { }

	public override void SetupTag(且丏丕上丗丝下三丞 丂丌丁丗一上七丌丘) { }

	public override void SetupTag(东丗丒不且下七丌三 丒丈且丘丁丅丗且三) { }

	private void 丌丅七万不丟丐世丐() { }

	private void 丗丏丈丕丅丑丞丘丈(丏丏不且丄丗不专丏 丄下丟丙丑一丄丘且) { }

	private void 业丕丗世与世专与丞() { }

	private void 丛丝丞丗丅丟丝下且() { }

}
