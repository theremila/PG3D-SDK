//Type is in global namespace

internal class BonusesParticlePool : MonoBehaviour
{
	private class BonusesParticlePoolItem
	{
		[SerializeField]
		internal 世丝三丌丏丕丂丕丞 typeBonus; //Field offset: 0x10
		[SerializeField]
		internal ParticleBonuse[] particles; //Field offset: 0x18

		public BonusesParticlePoolItem() { }

	}

	private static BonusesParticlePool 丑丝丈下下下丁丗丒; //Field offset: 0x0
	[SerializeField]
	private BonusesParticlePoolItem[] pool; //Field offset: 0x20
	[SerializeField]
	[Tooltip("0 - Ammo, 1 - Health, 2 - Armor")]
	private ParticleBonuse[] prefabs; //Field offset: 0x28
	private Int32[] 丏丛七专三丕丆世一; //Field offset: 0x30

	internal static BonusesParticlePool 丒丘丆丒丟丕万东东
	{
		internal get { } //Length: 286
	}

	private static BonusesParticlePool() { }

	public BonusesParticlePool() { }

	private void Awake() { }

	internal static BonusesParticlePool 丑下与丕一丈丅丁丛() { }

	internal void 专丏不与下丁丑丘三(int 专万丁丌且丌万丟丘, Player_move_c 丝丆丈丌丟丄丑下丌) { }

	private void 世七下丝且上丕丆丟(int 专万丁丌且丌万丟丘, out ParticleBonuse 丕丈丂丐专且丅丘下) { }

}
