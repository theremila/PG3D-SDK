//Type is in global namespace

public class ArmorRefs : MonoBehaviour
{
	public Transform mesh; //Field offset: 0x20
	public Transform leftBone; //Field offset: 0x28
	public Transform rightBone; //Field offset: 0x30
	[SerializeField]
	internal Transform[] spineBones; //Field offset: 0x38
	[SerializeField]
	[Tooltip("для отображения брони с партиклами в магазине инстантиейтим весь префаб")]
	internal bool InstatiateAsPrefab; //Field offset: 0x40

	public ArmorRefs() { }

}
