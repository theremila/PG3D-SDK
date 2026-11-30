namespace PGCompany;

[CreateAssetMenu(fileName = "ArmorSkinSettings", menuName = "Rilisoft/SO/Armor Skin Settings")]
public class ArmorSkinSettings : ScriptableObject
{
	[SerializeField]
	private List<String> _armorIds; //Field offset: 0x18
	[SerializeField]
	private string _localizationKey; //Field offset: 0x20
	[SerializeField]
	private string _parentArmorId; //Field offset: 0x28
	[SerializeField]
	private Vector3 _positionShop; //Field offset: 0x30
	[SerializeField]
	private Vector3 _rotationShop; //Field offset: 0x3C
	[SerializeField]
	private float _scaleShop; //Field offset: 0x48

	public List<String> ArmorIds
	{
		 get { } //Length: 5
	}

	public bool IsFree
	{
		 get { } //Length: 111
	}

	internal bool IsFromAvatarSet
	{
		internal get { } //Length: 84
	}

	internal int LevelOpen
	{
		internal get { } //Length: 84
	}

	public string LocalizationKey
	{
		 get { } //Length: 27
	}

	public string Name
	{
		 get { } //Length: 7
	}

	internal Vector3 PositionShop
	{
		internal get { } //Length: 19
	}

	internal 七丈丂专丐丒丄专东 Price
	{
		internal get { } //Length: 84
	}

	internal Vector3 RotationShop
	{
		internal get { } //Length: 19
	}

	internal float ScaleShop
	{
		internal get { } //Length: 6
	}

	internal int SkinIndex
	{
		internal get { } //Length: 199
	}

	public ArmorSkinSettings() { }

	public List<String> get_ArmorIds() { }

	public bool get_IsFree() { }

	internal bool get_IsFromAvatarSet() { }

	internal int get_LevelOpen() { }

	public string get_LocalizationKey() { }

	public string get_Name() { }

	internal Vector3 get_PositionShop() { }

	internal 七丈丂专丐丒丄专东 get_Price() { }

	internal Vector3 get_RotationShop() { }

	internal float get_ScaleShop() { }

	internal int get_SkinIndex() { }

	public List<Int32> 丌丆丙丝丙与丛下丐() { }

	public int 不丝专万上丐丌丟上() { }

}
