//Type is in global namespace

public class ProgressBarHealth : MonoBehaviour
{
	internal enum 丐丕丏丅东丏丘且丑 : int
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
	private float 丝丝世丌东丆丝丅业; //Field offset: 0x60
	public 丐丕丏丅东丏丘且丑 curTypeBar; //Field offset: 0x64
	private float 丒且丐下丏世丛丝丆; //Field offset: 0x68
	private float 丙与不三丙丟业上丄; //Field offset: 0x6C
	private StringBuilder 业丛下下丌丅丑丛且; //Field offset: 0x70

	private float 一丝业丂业丌丐与丗
	{
		private get { } //Length: 735
	}

	private float 下丛丐万三丏丑丏丝
	{
		private get { } //Length: 976
	}

	private float 丞与三与专专丟丂丑
	{
		private get { } //Length: 942
	}

	private static ProgressBarHealth() { }

	public ProgressBarHealth() { }

	public void SetTypeBar(丐丕丏丅东丏丘且丑 丙下丘丙东丌丑丒丛) { }

	private void Start() { }

	private void Update() { }

	public void UpdateHealthBar(float 丂丄丌丄丌丁业丟丒 = -1) { }

	public void UpdateStringBuilder() { }

	private float 丑三与丒丕丞丘丕丒() { }

	private float 丝上丕不业丆东下世() { }

	private float 丟丒丕世不丏业丘丗() { }

}
