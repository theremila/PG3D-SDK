namespace Rilisoft;

public class UICenterOnPanelComponent : MonoBehaviour
{
	[SerializeField]
	[丐丂丅东东丂丂丄丆]
	protected bool _centered; //Field offset: 0x20
	[SerializeField]
	[丐丂丅东东丂丂丄丆]
	protected UIPanel _panel; //Field offset: 0x28
	[SerializeField]
	public 上七七丑丂丌下丛丌 Direction; //Field offset: 0x30
	protected Vector2 不世三世且丌丑丗业; //Field offset: 0x34
	[SerializeField]
	public UnityEvent OnCentered; //Field offset: 0x40
	[SerializeField]
	public UnityEvent OnCenteredLoss; //Field offset: 0x48
	[SerializeField]
	public float Slack; //Field offset: 0x50

	public Vector3 丑丒丅三业且下七万
	{
		 get { } //Length: 140
	}

	public bool 丙丁丛丞丟丈丟东丈
	{
		 get { } //Length: 5
	}

	public 丙丘丄业七丗丂七丅 丙丘丄业七丗丂七丅
	{
		 get { } //Length: 173
	}

	public UICenterOnPanelComponent() { }

	private void Awake() { }

	public Vector3 get_Center() { }

	public 丙丘丄业七丗丂七丅 get_CenterDirection() { }

	public bool get_IsCentered() { }

	private void OnEnable() { }

	protected override void Update() { }

}
