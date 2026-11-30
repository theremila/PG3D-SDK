//Type is in global namespace

internal sealed class MaxLevelStateSwitch : PGBehaviour
{
	[SerializeField]
	private List<UILabel> textLabel; //Field offset: 0x50
	[SerializeField]
	private string maxLevel_Key; //Field offset: 0x58
	[SerializeField]
	private string notMaxLevel_Key; //Field offset: 0x60
	[SerializeField]
	private List<GameObject> maxLevel; //Field offset: 0x68
	[SerializeField]
	private List<GameObject> notMaxLevel; //Field offset: 0x70

	public MaxLevelStateSwitch() { }

	private void OnEnable() { }

}
