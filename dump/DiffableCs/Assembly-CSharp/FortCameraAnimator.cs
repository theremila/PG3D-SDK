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
	private float 丘丞业丁丟业万丌丆; //Field offset: 0x38
	private Vector3 丏业丟丘丅丟丐七丒; //Field offset: 0x3C
	private Quaternion 下与丕下丏万丟万丒; //Field offset: 0x48
	private Vector3 与万丕业丙丝东丅丝; //Field offset: 0x58
	private Quaternion 丕丞丞丘世丕一专丝; //Field offset: 0x64
	[Header("Параметры анимации")]
	public AnimationCurve moveSpeed; //Field offset: 0x78
	public AnimationCurve moveY; //Field offset: 0x80

	public FortCameraAnimator() { }

	public void GoTo(FortItemGroupType 东上业丞丂丕一丕丌, string 专丝专万丂且丈丘一 = "") { }

	public void OnCenter() { }

	private void Update() { }

	private LookPoint 不丙丄东丅丁业丄丟(FortItemGroupType 东上业丞丂丕一丕丌, string 专丝专万丂且丈丘一 = "") { }

	private void 丏丘三丞一上且丄丈() { }

}
