//Type is in global namespace

internal sealed class AdvancedEffects : MonoBehaviour, 丌三业丗丞与丕下丅
{
	internal enum 丈丟且丟不丏丕丐丟 : int
	{
		none = 0,
		burning = 1,
		charm = 2,
	}

	internal struct 丘丅万七下万且三东
	{
		public 丈丟且丟不丏丕丐丟 七不与丅丛丌下东三; //Field offset: 0x0
		public float 丘丕丏丂丂丝业三丕; //Field offset: 0x4
		internal Player_move_c 丑丝东不且丂七且丞; //Field offset: 0x8

		public 丘丅万七下万且三东(丈丟且丟不丏丕丐丟 七不与丅丛丌下东三, float 丏一丒上丛丝丏三丌) { }

		public 丘丅万七下万且三东(丈丟且丟不丏丕丐丟 七不与丅丛丌下东三, float 丏一丒上丛丝丏三丌, int 丑丝东不且丂七且丞) { }

		public 丘丅万七下万且三东 专丏东上丗业万丏丗(float 丏一丒上丛丝丏三丌) { }

		public 丘丅万七下万且三东 专丏东上丗业万丏丗(float 丏一丒上丛丝丏三丌, int 丑丝东不且丂七且丞) { }

	}

	public bool syncInLocal; //Field offset: 0x20
	public bool dontSync; //Field offset: 0x21
	private PhotonView 丕丐丒业下丏丗丌且; //Field offset: 0x28
	private List<丘丅万七下万且三东> 丄丈丏丕丞业丄万丛; //Field offset: 0x30
	private GameObject 丕丄丗丙东专丑世丆; //Field offset: 0x38
	private GameObject 专七业七丄世且丟丟; //Field offset: 0x40
	private string 东与一丕丟业丄丕丏; //Field offset: 0x48

	public AdvancedEffects() { }

	public bool IsEffectActive(丈丟且丟不丏丕丐丟 七不与丅丛丌下东三) { }

	private void OnDestroy() { }

	public override bool OnEventFired(byte 东三丑丗丟丟丑丘与, Object[] 丐丂丑丁且上一三丟) { }

	public void SendAdvancedEffect(int 丕且一丌东不丙丁业, float 丘丛七丘丗世丝万下, int 下丒专万丌不丅世与 = -1) { }

	public void SendAdvancedEffect(丐下丏丘三丙上三三 丁万丏丌东丒丝三且, int 东三丑丗丟丟丑丘与, float 丏一丒上丛丝丏三丌, int 下丒专万丌不丅世与 = -1) { }

	private void Start() { }

	private void Update() { }

	internal bool 丄专丅且且丑丒丕专(丈丟且丟不丏丕丐丟 七不与丅丛丌下东三, Player_move_c 丑丝东不且丂七且丞) { }

	private void 丈业东丑丟上业三丒(丈丟且丟不丏丕丐丟 七不与丅丛丌下东三) { }

	internal void 与丝丟下专丄丕东丑(int 丕且一丌东不丙丁业, float 丘丛七丘丗世丝万下) { }

	private float 丏丐丝丗丘一丗七业() { }

	private void 丕一丗专丄万丂东丞(丈丟且丟不丏丕丐丟 七不与丅丛丌下东三, Player_move_c 丑丝东不且丂七且丞 = null) { }

	internal void 丟丙丑且与东丑丛且(int 丕且一丌东不丙丁业, float 丘丛七丘丗世丝万下, int 下丒专万丌不丅世与) { }

}
