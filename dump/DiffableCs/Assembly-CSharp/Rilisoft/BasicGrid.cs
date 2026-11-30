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

	public int 一丅且业丆丟七下丅
	{
		 get { } //Length: 4
		 set { } //Length: 16
	}

	public bool 七丙丐上万丕丅丒丆
	{
		 get { } //Length: 5
		 set { } //Length: 16
	}

	public bool 三丕东丙丙东三丌丘
	{
		 get { } //Length: 5
		 set { } //Length: 16
	}

	public int 丏丁上丆业七丘业丑
	{
		 get { } //Length: 4
		 set { } //Length: 16
	}

	public int 东丆丝丏世东丑丙丄
	{
		 get { } //Length: 4
		 set { } //Length: 16
	}

	public int 东丑不东业专不且丌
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

	public void set_CellHeight(int 丞丟丟上七丗不下丐) { }

	public void set_CellWidth(int 丞丟丟上七丗不下丐) { }

	public void set_Invert(bool 丞丟丟上七丗不下丐) { }

	public void set_MaxHoirizontalCells(int 丞丟丟上七丗不下丐) { }

	public void set_MaxVerticalCells(int 丞丟丟上七丗不下丐) { }

	public void set_VerticalPriority(bool 丞丟丟上七丗不下丐) { }

	[ContextMenu("UpdatePositions")]
	public void UpdatePositions() { }

}
