//Type is in global namespace

internal class ChangeColorDungeonWindow : MonoBehaviour
{
	private struct ColorByNameMap
	{
		public string nameMap; //Field offset: 0x0
		public Color colorMap; //Field offset: 0x8

	}

	[SerializeField]
	private List<ColorByNameMap> _colorByNameMap; //Field offset: 0x20
	[SerializeField]
	private UIWidget _uiObject; //Field offset: 0x28

	public ChangeColorDungeonWindow() { }

	private void OnEnable() { }

}
