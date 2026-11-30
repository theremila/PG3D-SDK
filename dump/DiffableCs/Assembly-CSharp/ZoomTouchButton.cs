//Type is in global namespace

public class ZoomTouchButton : TouchButtonDelayed
{
	public GameObject zoomIcon; //Field offset: 0xB0
	public GameObject hornIcon; //Field offset: 0xB8

	public ZoomTouchButton() { }

	public virtual void ButtonUpdate() { }

	public virtual bool CanPress() { }

	public virtual bool IsActive() { }

}
