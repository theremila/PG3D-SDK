//Type is in global namespace

internal sealed class AdvancedEffects : MonoBehaviour, 三上丏丆东丙下丂丐
{
	internal enum 七丙东万世丟丝丄丄 : int
	{
		none = 0,
		burning = 1,
		charm = 2,
	}

	internal struct 丕丐东丞上世丒丌丟
	{
		public 七丙东万世丟丝丄丄 丘丄且丌丁丐丝丂丅; //Field offset: 0x0
		public float 下上与世业丕万且丗; //Field offset: 0x4
		internal Player_move_c 丂且一丙丅丄丆丕下; //Field offset: 0x8

		public 丕丐东丞上世丒丌丟(七丙东万世丟丝丄丄 丘丄且丌丁丐丝丂丅, float 与丒丘一丌不万万丘) { }

		public 丕丐东丞上世丒丌丟(七丙东万世丟丝丄丄 丘丄且丌丁丐丝丂丅, float 与丒丘一丌不万万丘, int 丂且一丙丅丄丆丕下) { }

		public 丕丐东丞上世丒丌丟 丟丂丁三一丟丌丁丙(float 与丒丘一丌不万万丘) { }

		public 丕丐东丞上世丒丌丟 丟丂丁三一丟丌丁丙(float 与丒丘一丌不万万丘, int 丂且一丙丅丄丆丕下) { }

	}

	public bool syncInLocal; //Field offset: 0x20
	public bool dontSync; //Field offset: 0x21
	private PhotonView 丅丄丑东丏丝丛业丘; //Field offset: 0x28
	private List<丕丐东丞上世丒丌丟> 丌上业丑一丘丅丝丝; //Field offset: 0x30
	private GameObject 丗丑丆世七下专丕丄; //Field offset: 0x38
	private GameObject 丞丑下与丈一不丆世; //Field offset: 0x40
	private string 业上丛世一丆且东东; //Field offset: 0x48

	public AdvancedEffects() { }

	public bool IsEffectActive(七丙东万世丟丝丄丄 丘丄且丌丁丐丝丂丅) { }

	private void OnDestroy() { }

	public override bool OnEventFired(byte 丏丛七专三丕丆世一, Object[] 丌丗与丈丂下丂丛七) { }

	public void SendAdvancedEffect(int 一丛丈不丟东丈丈且, float 业三万丌一丞丝丞丘, int 丏不万丝东上丅上丙 = -1) { }

	public void SendAdvancedEffect(丆与丘万丌丒丒丌丁 丑与丆丟丂不丕丝丕, int 丏丛七专三丕丆世一, float 与丒丘一丌不万万丘, int 丏不万丝东上丅上丙 = -1) { }

	private void Start() { }

	private void Update() { }

	private void 下一丕丘丂七丂专与(七丙东万世丟丝丄丄 丘丄且丌丁丐丝丂丅) { }

	internal bool 下与业丏丈一世丆三(七丙东万世丟丝丄丄 丘丄且丌丁丐丝丂丅, Player_move_c 丂且一丙丅丄丆丕下) { }

	internal void 专三丙三丛丒丌丄丆(int 一丛丈不丟东丈丈且, float 业三万丌一丞丝丞丘, int 丏不万丝东上丅上丙) { }

	private float 世丘世丐三上万七丈() { }

	private void 丟三丝丑东丑业丌一(七丙东万世丟丝丄丄 丘丄且丌丁丐丝丂丅, Player_move_c 丂且一丙丅丄丆丕下 = null) { }

	internal void 丟丑丅丙与丅丟不丗(int 一丛丈不丟东丈丈且, float 业三万丌一丞丝丞丘) { }

}
