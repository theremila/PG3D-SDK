//Type is in global namespace

public class ProgressBarHealth : MonoBehaviour
{
	internal enum 丅丒丒丗业丞丑丐丂 : int
	{
		Off = 0,
		Health = 1,
		Armor = 2,
		Mech = 3,
		Demon = 4,
		Samurai = 5,
		injured = 6,
		Vehicle = 7,
	}

	public static bool ShowRealHealth; //Field offset: 0x0
	public Color[] barColors; //Field offset: 0x20
	public Color[] barBackColors; //Field offset: 0x28
	public GameObject healthBar; //Field offset: 0x30
	public Transform healthProgress; //Field offset: 0x38
	public UILabel healthLabel; //Field offset: 0x40
	public UISprite healthSprite; //Field offset: 0x48
	public UIBasicSprite barSprite; //Field offset: 0x50
	public UIBasicSprite barBackSprite; //Field offset: 0x58
	private float 丛下上丈丆一丞一且; //Field offset: 0x60
	public 丅丒丒丗业丞丑丐丂 curTypeBar; //Field offset: 0x64
	private float 丘丆专丅不三三丕与; //Field offset: 0x68
	private float 丞万丗丂丛丏丅下业; //Field offset: 0x6C
	private StringBuilder 上丒一丂丏丂丕业七; //Field offset: 0x70

	private float 一丆丝万丆丄丙丝丁
	{
		private get { } //Length: 942
	}

	private float 丄丙丗丅丟三丛丏丄
	{
		private get { } //Length: 976
	}

	private float 丐万丌七丆丞丒万三
	{
		private get { } //Length: 735
	}

	private static ProgressBarHealth() { }

	public ProgressBarHealth() { }

	public void SetTypeBar(丅丒丒丗业丞丑丐丂 丕专丐丆丝丙七丁丒) { }

	private void Start() { }

	private void Update() { }

	public void UpdateHealthBar(float 丆丄不丗业丞与世丅 = -1) { }

	public void UpdateStringBuilder() { }

	private float 丅丁丟丘七业与丆丘() { }

	private float 丐东丂丞丛业东丞一() { }

	private float 丑上丝专不丑丑七丙() { }

}
