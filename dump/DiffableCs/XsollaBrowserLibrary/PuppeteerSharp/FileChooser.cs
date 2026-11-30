namespace PuppeteerSharp;

internal class FileChooser
{
	private readonly IElementHandle _element; //Field offset: 0x10
	private bool _handled; //Field offset: 0x18
	[CompilerGenerated]
	private readonly bool <IsMultiple>k__BackingField; //Field offset: 0x19

	internal FileChooser(IElementHandle element, PageFileChooserOpenedResponse e) { }

}
