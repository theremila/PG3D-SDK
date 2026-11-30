namespace PGCompany.Gui;

public class HealthBarData
{
	public Renderer renderer; //Field offset: 0x10
	public Renderer BackRenderer; //Field offset: 0x18
	[Space(10)]
	public float offsetGreenBar; //Field offset: 0x20
	public float offsetRedBar; //Field offset: 0x24
	public float offsetBlueBar; //Field offset: 0x28
	[Space(10)]
	public float minAlphaChanelHpLine; //Field offset: 0x2C
	public float maxAlphaChanelHpLine; //Field offset: 0x30
	[Header("Settings for use some materials")]
	[Space(10)]
	public bool isNeedToUseThroughWall; //Field offset: 0x34
	public bool isNeedToShowTeammate; //Field offset: 0x35
	public 下丅丙丂丈上丌下丟 ShowingMaterialType; //Field offset: 0x38

	public HealthBarData() { }

}
