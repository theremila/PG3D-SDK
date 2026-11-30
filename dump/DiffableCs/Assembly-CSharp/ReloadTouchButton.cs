//Type is in global namespace

public class ReloadTouchButton : TouchButtonDelayed
{
	public UITexture reloadProgress; //Field offset: 0xB0

	public ReloadTouchButton() { }

	public virtual bool CanPress() { }

	public virtual bool IsActive() { }

}
