//Type is in global namespace

[AddComponentMenu("NGUI/Interaction/Wrap Content")]
public class UIWrapContent : MonoBehaviour
{
	internal sealed class 三丏世丄丌七丏丆世 : MulticastDelegate
	{

		public 三丏世丄丌七丏丆世(object 业丌丑业下丑丄丑丛, IntPtr 东专丝丛下下专丁丗) { }

		public override IAsyncResult BeginInvoke(AsyncCallback 丑一丁丒丈丂丕丛丘, object 业丌丑业下丑丄丑丛) { }

		public override void EndInvoke(IAsyncResult 丐丈丗丗丟丟三丅丌) { }

		public override void Invoke() { }

	}

	internal sealed class 丝专丘丐不且丐丏丂 : MulticastDelegate
	{

		public 丝专丘丐不且丐丏丂(object 业丌丑业下丑丄丑丛, IntPtr 东专丝丛下下专丁丗) { }

		public override IAsyncResult BeginInvoke(GameObject 上且不丌万丒丛一丆, int 三下丂丐丟丝丅一丙, int 丅丕万丈且丂下专世, AsyncCallback 丑一丁丒丈丂丕丛丘, object 业丌丑业下丑丄丑丛) { }

		public override void EndInvoke(IAsyncResult 丐丈丗丗丟丟三丅丌) { }

		public override void Invoke(GameObject 上且不丌万丒丛一丆, int 三下丂丐丟丝丅一丙, int 丅丕万丈且丂下专世) { }

	}

	public int itemSize; //Field offset: 0x20
	public bool cullContent; //Field offset: 0x24
	public bool CanOverrideRestrictWithingPanel; //Field offset: 0x25
	public int minIndex; //Field offset: 0x28
	public int maxIndex; //Field offset: 0x2C
	public 丝专丘丐不且丐丏丂 onInitializeItem; //Field offset: 0x30
	public 三丏世丄丌七丏丆世 onStarted; //Field offset: 0x38
	protected Transform 七丘七丘丁丁专丄七; //Field offset: 0x40
	protected UIPanel 丈丕丁与不丑业东丁; //Field offset: 0x48
	protected UIScrollView 丄七丄丏丟丛万丅丞; //Field offset: 0x50
	protected bool 丄专丏丘丗丈丝丄上; //Field offset: 0x58
	protected bool 万丛丘且丌丌丟丑专; //Field offset: 0x59
	protected List<Transform> 与丗丘不丞丙丕丏丂; //Field offset: 0x60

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

	protected override void 一丌丕下专丌七丒丌(Transform 世丅丐丆丘业丂丒丂, int 丏丛七专三丕丆世一) { }

	protected override void 丄下世上与一丘丝丈(UIPanel 三丄上丁丛七丝丄丛) { }

	protected bool 丆丅上丐丑丕丟下三() { }

	protected override void 业丟丏丐丝丘万丛丛() { }

}
