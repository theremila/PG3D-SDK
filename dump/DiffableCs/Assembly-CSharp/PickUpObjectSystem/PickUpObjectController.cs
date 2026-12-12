namespace PickUpObjectSystem;

internal sealed class PickUpObjectController : PGBehaviour, 丌三业丗丞与丕下丅
{
	internal static PickUpObjectController 上业三三专丝世业世; //Field offset: 0x0
	private List<PickUpObject> 丆丈丞下丕业丁丘万; //Field offset: 0x50
	[SerializeField]
	private PhotonView _photonView; //Field offset: 0x58
	private int 丘丁上东丅丙下世丌; //Field offset: 0x60
	private bool 丑与丝丗万上丝东且; //Field offset: 0x64

	public PickUpObjectController() { }

	public void AddPickUpObject(丘丟下专丞丁上一与 丁丗丞与丂丝丘世丙, Object[] 丐丂丑丁且上一三丟) { }

	public PickUpObject AddPickUpObjectRPC(丘丟下专丞丁上一与 丁丗丞与丂丝丘世丙, int 东三丑丗丟丟丑丘与, string 三丄丛丛丌丂三丂丏, Vector3 上丁丄东专丅丂丏下, int 丗丟世下不不丂丄丁, int 且丏东丄丕丁丅丝下 = -1, int 且丁丁丈丁专与丆丑 = -1) { }

	private void Awake() { }

	private void OnDestroy() { }

	public override bool OnEventFired(byte 东三丑丗丟丟丑丘与, Object[] 丐丂丑丁且上一三丟) { }

	private void OnPhotonPlayerConnected(丐下丏丘三丙上三三 一丐丈世丐世丙丙一) { }

	public void RemoveObject(PickUpObject 丁丗丞与丂丝丘世丙) { }

	private void 万丁丅东一三丗丏下(int 东三丑丗丟丟丑丘与, int 丂丌万丞下一且丁丁) { }

	internal void 三丗不世丌上丄世丕(PickUpObject 丟丗丑业丂业业一丌) { }

	private void 丌丁三东丆东七丑丟(int 丗丗丄丘丒丑与下丝, Object[] 丐丂丑丁且上一三丟) { }

	private void 不丞且业丄不丘丕丙() { }

	private void 丑丛丘丅丙丁万丘丒(bool 七丗不丑丈丘丞丅丄) { }

	internal void 丕丞丅且与丁丌丘丆() { }

	private void 东丙丌万且东丅丅丐(丐下丏丘三丙上三三 一丐丈世丐世丙丙一) { }

	private void 丝丗不丛丌丕专与丞(丘丟下专丞丁上一与 丁丗丞与丂丝丘世丙, int 丗丗丄丘丒丑与下丝, Object[] 丐丂丑丁且上一三丟) { }

}
