//Type is in global namespace

public class ParkourSettingsForLevel
{
	public string LevelName; //Field offset: 0x10
	public int parkourTimeForGetTwoStars; //Field offset: 0x18
	public int parkourTimeForGetThreeStars; //Field offset: 0x1C
	public int parkourTimeForDefeatEasy; //Field offset: 0x20
	public int parkourTimeForDefeatMedium; //Field offset: 0x24
	public int parkourTimeForDefeatHard; //Field offset: 0x28
	public int parkourCheckPointEasy; //Field offset: 0x2C
	public int parkourCheckPointMedium; //Field offset: 0x30
	public int parkourCheckPointHard; //Field offset: 0x34
	public int parkourTotalEnemiesToKill; //Field offset: 0x38

	public int parkourTimeForDefeate
	{
		 get { } //Length: 114
	}

	public ParkourSettingsForLevel() { }

	public int get_parkourTimeForDefeate() { }

}
