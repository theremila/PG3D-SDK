namespace PuppeteerSharp;

internal class FrameTree
{
	[CompilerGenerated]
	private FramePayload <Frame>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private List<FrameTree> <Childs>k__BackingField; //Field offset: 0x18

	internal List<FrameTree> Childs
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		internal set { } //Length: 13
	}

	internal FramePayload Frame
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		internal set { } //Length: 13
	}

	internal FrameTree() { }

	internal FrameTree(PageGetFrameTreeItem frameTree) { }

	[CompilerGenerated]
	internal List<FrameTree> get_Childs() { }

	[CompilerGenerated]
	internal FramePayload get_Frame() { }

	private void LoadChilds(FrameTree frame, PageGetFrameTreeItem frameTree) { }

	[CompilerGenerated]
	internal void set_Childs(List<FrameTree> value) { }

	[CompilerGenerated]
	internal void set_Frame(FramePayload value) { }

}
