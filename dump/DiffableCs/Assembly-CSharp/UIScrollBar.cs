//Type is in global namespace

[AddComponentMenu("NGUI/Interaction/NGUI Scroll Bar")]
[ExecuteInEditMode]
public class UIScrollBar : UISlider
{
	private enum 上七七丑丂丌下丛丌 : int
	{
		Horizontal = 0,
		Vertical = 1,
		Upgraded = 2,
	}

	[HideInInspector]
	[SerializeField]
	protected float mSize; //Field offset: 0x88
	[HideInInspector]
	[SerializeField]
	private float mScroll; //Field offset: 0x8C
	[HideInInspector]
	[SerializeField]
	private 上七七丑丂丌下丛丌 mDir; //Field offset: 0x90

	public float 丅丟世丗丝丁丕万丗
	{
		 get { } //Length: 9
		 set { } //Length: 401
	}

	[Obsolete("Use 'value' instead")]
	public float 万东七丌三下丏一丘
	{
		 get { } //Length: 70
		 set { } //Length: 8
	}

	public UIScrollBar() { }

	public virtual void ForceUpdate() { }

	public float get_barSize() { }

	public float get_scrollValue() { }

	public void set_barSize(float 丞丟丙丅下万丒丙七) { }

	public void set_scrollValue(float 丞丟丙丅下万丒丙七) { }

	protected virtual void 丌丑丒丑丗丗万丘丏() { }

	protected virtual void 丙东丗丂上上且丅丆() { }

	protected virtual float 丙丞丟丑三丅且丅丙(Vector2 丑丏东丏丐丂与丁丆) { }

}
