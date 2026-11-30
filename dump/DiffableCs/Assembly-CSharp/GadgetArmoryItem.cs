//Type is in global namespace

public class GadgetArmoryItem : MonoBehaviour
{
	public bool isReplaceOnlyHands; //Field offset: 0x20
	public bool isReplaceOnlyMask; //Field offset: 0x21
	public GameObject gadgetPoint; //Field offset: 0x28
	public bool ignoreGadgetPointForColoring; //Field offset: 0x30
	public List<GameObject> noFillPersSkinObjects; //Field offset: 0x38
	[Header("For ReplaceOnlyHands")]
	public Transform LeftArmorHand; //Field offset: 0x40
	public Transform RightArmorHand; //Field offset: 0x48
	public SkinnedMeshRenderer renderArms; //Field offset: 0x50

	public GadgetArmoryItem() { }

	private void Awake() { }

	internal void 丞丏上世丛且丄丄丆() { }

}
