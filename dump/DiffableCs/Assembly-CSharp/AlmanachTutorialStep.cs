//Type is in global namespace

public class AlmanachTutorialStep : MonoBehaviour
{
	protected AlmanachTutorialManager 与三丄丄丌丟丑丗丗; //Field offset: 0x20
	public string id; //Field offset: 0x28
	public string localKey; //Field offset: 0x30
	public bool setPositionOnUpdate; //Field offset: 0x38
	public int index; //Field offset: 0x3C
	[SerializeField]
	private UILabel label; //Field offset: 0x40
	public Transform arrowPoint; //Field offset: 0x48

	public AlmanachTutorialStep() { }

	public override void CompleteStep() { }

	public override void Init(AlmanachTutorialManager 与三丄丄丌丟丑丗丗) { }

	public override bool IsComplete() { }

	public override void SetPosition() { }

	public override void StartStep() { }

	public override void Update() { }

}
