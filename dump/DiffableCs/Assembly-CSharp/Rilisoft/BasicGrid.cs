namespace Rilisoft;

[ExecuteInEditMode]
internal class BasicGrid : MonoBehaviour
{
	[SerializeField]
	private int _cellWidth; //Field offset: 0x20
	[SerializeField]
	private int _cellHeight; //Field offset: 0x24
	[SerializeField]
	private int _maxHoirizontalCells; //Field offset: 0x28
	[SerializeField]
	private int _maxVerticalCells; //Field offset: 0x2C
	[SerializeField]
	private bool _verticalPriority; //Field offset: 0x30
	[SerializeField]
	private bool _invert; //Field offset: 0x31

	public int 丏丛丁丈丆丛丏丒丁
	{
		 get { } //Length: 4
		 set { } //Length: 16
	}

	public int 丐世不丙丆丄丌丂丁
	{
		 get { } //Length: 4
		 set { } //Length: 16
	}

	public bool 且一业丏丈业丑上业
	{
		 get { } //Length: 5
		 set { } //Length: 16
	}

	public int 丕三丘丂下东丏业世
	{
		 get { } //Length: 4
		 set { } //Length: 16
	}

	public bool 世且上世丂与丂世世
	{
		 get { } //Length: 5
		 set { } //Length: 16
	}

	public int 丟丘丒丅东丑丐丙不
	{
		 get { } //Length: 4
		 set { } //Length: 16
	}

	public BasicGrid() { }

	public int get_CellHeight() { }

	public int get_CellWidth() { }

	public bool get_Invert() { }

	public int get_MaxHoirizontalCells() { }

	public int get_MaxVerticalCells() { }

	public bool get_VerticalPriority() { }

	public void set_CellHeight(int 丞丟丙丅下万丒丙七) { }

	public void set_CellWidth(int 丞丟丙丅下万丒丙七) { }

	public void set_Invert(bool 丞丟丙丅下万丒丙七) { }

	public void set_MaxHoirizontalCells(int 丞丟丙丅下万丒丙七) { }

	public void set_MaxVerticalCells(int 丞丟丙丅下万丒丙七) { }

	public void set_VerticalPriority(bool 丞丟丙丅下万丒丙七) { }

	[ContextMenu("UpdatePositions")]
	public void UpdatePositions() { }

}
