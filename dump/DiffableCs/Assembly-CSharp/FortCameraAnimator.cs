//Type is in global namespace

[ExecuteInEditMode]
public class FortCameraAnimator : MonoBehaviour
{
	internal class LookPoint
	{
		[Header("Взять позицию камеры из слота")]
		public bool getCameraPos; //Field offset: 0x10
		[Header("Для оверрайда анимации слота")]
		public string overrideItemName; //Field offset: 0x18
		public FortItemGroupType parentSlot; //Field offset: 0x20
		public Vector3 pos; //Field offset: 0x24
		[Header("Для превью")]
		public bool Preview; //Field offset: 0x30
		[Header("Параметры слота")]
		public Quaternion rot; //Field offset: 0x34
		[Header("Присвоить текущую позицию камеры слоту")]
		public bool setCameraPos; //Field offset: 0x44
		public FortItemGroupType slot; //Field offset: 0x48
		[Header("Имя(не обязательно)")]
		public string slotName; //Field offset: 0x50

		public LookPoint() { }

	}

	public Camera animCamera; //Field offset: 0x20
	[Header("Время перелета в секундах")]
	public float animTime; //Field offset: 0x28
	[HideInInspector]
	public bool isAnimated; //Field offset: 0x2C
	[Header("Список точек обзора")]
	public List<LookPoint> LookPoints; //Field offset: 0x30
	private float 丙上与丄三丏丐丆下; //Field offset: 0x38
	private Vector3 上丑丞丛丑丘丞丈东; //Field offset: 0x3C
	private Quaternion 且丁万丗丕专下业丞; //Field offset: 0x48
	private Vector3 丘三丐丅专七丝丈丝; //Field offset: 0x58
	private Quaternion 丆丕七万不丑丟丈丘; //Field offset: 0x64
	[Header("Параметры анимации")]
	public AnimationCurve moveSpeed; //Field offset: 0x78
	public AnimationCurve moveY; //Field offset: 0x80

	public FortCameraAnimator() { }

	public void GoTo(FortItemGroupType 丒丞三丘且丗丕丂七, string 上东丏世丄业七丄世 = "") { }

	public void OnCenter() { }

	private void Update() { }

	private void 一丂下专不世丁丁专() { }

	private LookPoint 下丏丝丈东丗一丝万(FortItemGroupType 丒丞三丘且丗丕丂七, string 上东丏世丄业七丄世 = "") { }

}
