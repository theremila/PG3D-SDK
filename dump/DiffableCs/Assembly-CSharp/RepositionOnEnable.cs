//Type is in global namespace

internal sealed class RepositionOnEnable : MonoBehaviour
{
	[SerializeField]
	private WidgetLayout widgetLayout; //Field offset: 0x20
	[SerializeField]
	private GridLayout gridLayout; //Field offset: 0x28
	[SerializeField]
	private UIGrid grid; //Field offset: 0x30

	public RepositionOnEnable() { }

	private void OnEnable() { }

}
