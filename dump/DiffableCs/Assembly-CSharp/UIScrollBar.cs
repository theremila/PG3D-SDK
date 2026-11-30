//Type is in global namespace

[AddComponentMenu("NGUI/Interaction/NGUI Scroll Bar")]
[ExecuteInEditMode]
public class UIScrollBar : UISlider
{
	private enum 且上丕东丟万东丁业 : int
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
	private 且上丕东丟万东丁业 mDir; //Field offset: 0x90

	[Obsolete("Use 'value' instead")]
	public float 丁七且七丅丅丄一万
	{
		 get { } //Length: 70
		 set { } //Length: 8
	}

	public float 丄丌不丄丞与丗丛且
	{
		 get { } //Length: 9
		 set { } //Length: 401
	}

	public UIScrollBar() { }

	public virtual void ForceUpdate() { }

	public float get_barSize() { }

	public float get_scrollValue() { }

	public void set_barSize(float 丞丟丟上七丗不下丐) { }

	public void set_scrollValue(float 丞丟丟上七丗不下丐) { }

	protected virtual void 与七丆不上上丄丗万() { }

	protected virtual void 丝丂一世丛三丘丏万() { }

	protected virtual float 丞一丕与七丒丑且丛(Vector2 不上万丏丆万丙下一) { }

}
