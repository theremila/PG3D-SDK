//Type is in global namespace

[AddComponentMenu("NGUI/Interaction/Wrap Content")]
public class UIWrapContent : MonoBehaviour
{
	internal sealed class 丏丆业东东丝三且丏 : MulticastDelegate
	{

		public 丏丆业东东丝三且丏(object 万东丕丁不丆丟丌一, IntPtr 丆不丕丝丆丏丄上丟) { }

		public override IAsyncResult BeginInvoke(AsyncCallback 东七下丆且丗东丏丞, object 万东丕丁不丆丟丌一) { }

		public override void EndInvoke(IAsyncResult 丛丁丐丈不下丑丈丈) { }

		public override void Invoke() { }

	}

	internal sealed class 东丂不丒万不三丝丈 : MulticastDelegate
	{

		public 东丂不丒万不三丝丈(object 万东丕丁不丆丟丌一, IntPtr 丆不丕丝丆丏丄上丟) { }

		public override IAsyncResult BeginInvoke(GameObject 丂丄丝丂业一丝丆丟, int 丌丂丟丁不丕万丆丙, int 与丞丙丟丁丄且丄丕, AsyncCallback 东七下丆且丗东丏丞, object 万东丕丁不丆丟丌一) { }

		public override void EndInvoke(IAsyncResult 丛丁丐丈不下丑丈丈) { }

		public override void Invoke(GameObject 丂丄丝丂业一丝丆丟, int 丌丂丟丁不丕万丆丙, int 与丞丙丟丁丄且丄丕) { }

	}

	public int itemSize; //Field offset: 0x20
	public bool cullContent; //Field offset: 0x24
	public bool CanOverrideRestrictWithingPanel; //Field offset: 0x25
	public int minIndex; //Field offset: 0x28
	public int maxIndex; //Field offset: 0x2C
	public 东丂不丒万不三丝丈 onInitializeItem; //Field offset: 0x30
	public 丏丆业东东丝三且丏 onStarted; //Field offset: 0x38
	protected Transform 七三业专丙丄丝上丈; //Field offset: 0x40
	protected UIPanel 专丟不丆一七专丛东; //Field offset: 0x48
	protected UIScrollView 业丅丏丆丝一丝丛丛; //Field offset: 0x50
	protected bool 业丗丝丐丕丁一丏丗; //Field offset: 0x58
	protected bool 且专丕丗丏丅丄丘丟; //Field offset: 0x59
	protected List<Transform> 上一东丌丛丝三丆丁; //Field offset: 0x60

	public UIWrapContent() { }

	private void OnValidate() { }

	[ContextMenu("Sort Alphabetically")]
	public override void SortAlphabetically() { }

	[ContextMenu("Sort Based on Scroll Movement")]
	public override void SortBasedOnScrollMovement() { }

	[ContextMenu("Sort By positions")]
	public override void SortByPositions() { }

	protected override void Start() { }

	public override void WrapContent() { }

	protected override void 丅丅丐东上丄一丙丑(UIPanel 与丛丆丌与丞丂丗丐) { }

	protected bool 丅下不丕且专丒业丏() { }

	protected override void 与丛一上丐丈丐与丌(Transform 万丙且丕丑丛丕下下, int 东三丑丗丟丟丑丘与) { }

	protected override void 丟丆丛上下丈不下丘() { }

}
