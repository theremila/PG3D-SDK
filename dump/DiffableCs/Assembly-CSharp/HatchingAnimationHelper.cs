//Type is in global namespace

public class HatchingAnimationHelper : MonoBehaviour
{
	public Transform cardOverridePoint; //Field offset: 0x20
	public Transform[] cards; //Field offset: 0x28
	public float lerpTime; //Field offset: 0x30
	public Single[] timers; //Field offset: 0x38
	[SerializeField]
	private GameObject parent; //Field offset: 0x40
	public UILabel tapToClose; //Field offset: 0x48

	public HatchingAnimationHelper() { }

	private void LateUpdate() { }

	public void OnCardShown() { }

	private void OnEnable() { }

	public void OnGetPetCards() { }

	public void StartCardLerp(int 丟丝万丏丟丑丈丗业) { }

}
