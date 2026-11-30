//Type is in global namespace

internal class BearMechBody : MonoBehaviour
{
	public AudioClip mechBearActivSound; //Field offset: 0x20
	public GameObject mechBearBody; //Field offset: 0x28
	public Animation mechBearBodyAnimation; //Field offset: 0x30
	public SkinnedMeshRenderer mechBearBodyRenderer; //Field offset: 0x38
	public SkinnedMeshRenderer mechBearHandRenderer; //Field offset: 0x40
	public GameObject mechBearHands; //Field offset: 0x48
	public SynhRotationWithGameObject mechBearSyncRot; //Field offset: 0x50
	public Transform mechHeadTransform; //Field offset: 0x58
	public Transform bearHeadColliderPivot; //Field offset: 0x60
	public Animation wingsBearAnimation; //Field offset: 0x68
	public GameObject wingsPointBear; //Field offset: 0x70

	public BearMechBody() { }

}
