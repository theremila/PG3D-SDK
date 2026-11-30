//Type is in global namespace

internal sealed class WidgetLayoutFixedEnds : PGBehaviour
{
	public UIWidget widget; //Field offset: 0x50
	public WidgetLayout widgetLayout; //Field offset: 0x58
	public bool repositionOnEnable; //Field offset: 0x60

	public WidgetLayoutFixedEnds() { }

	private void OnEnable() { }

	public void Reposition() { }

}
