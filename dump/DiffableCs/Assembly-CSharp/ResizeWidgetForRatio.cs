//Type is in global namespace

public class ResizeWidgetForRatio : MonoBehaviour
{
	[SerializeField]
	private UIWidget[] widgets; //Field offset: 0x20
	[SerializeField]
	private Vector2 sizeFor4x3; //Field offset: 0x28
	[SerializeField]
	private Vector2 sizeFor16x9; //Field offset: 0x30
	public bool isLabels; //Field offset: 0x38
	[SerializeField]
	private int fontSizeFor4x3; //Field offset: 0x3C
	[SerializeField]
	private int fontSizeFor16x9; //Field offset: 0x40

	public ResizeWidgetForRatio() { }

	private void Start() { }

}
