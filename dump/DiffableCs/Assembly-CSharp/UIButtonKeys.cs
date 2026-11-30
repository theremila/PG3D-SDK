//Type is in global namespace

[AddComponentMenu("NGUI/Interaction/Button Keys (Legacy)")]
[ExecuteInEditMode]
public class UIButtonKeys : UIKeyNavigation
{
	public UIButtonKeys selectOnClick; //Field offset: 0x60
	public UIButtonKeys selectOnUp; //Field offset: 0x68
	public UIButtonKeys selectOnDown; //Field offset: 0x70
	public UIButtonKeys selectOnLeft; //Field offset: 0x78
	public UIButtonKeys selectOnRight; //Field offset: 0x80

	public UIButtonKeys() { }

	protected virtual void OnEnable() { }

	public void Upgrade() { }

}
