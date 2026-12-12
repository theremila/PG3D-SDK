//Type is in global namespace

internal class BonusesParticlePool : MonoBehaviour
{
	private class BonusesParticlePoolItem
	{
		[SerializeField]
		internal 丈丆上丟三丘上丁不 typeBonus; //Field offset: 0x10
		[SerializeField]
		internal ParticleBonuse[] particles; //Field offset: 0x18

		public BonusesParticlePoolItem() { }

	}

	private static BonusesParticlePool 丛丗丝丌丒专丘丏丂; //Field offset: 0x0
	[SerializeField]
	private BonusesParticlePoolItem[] pool; //Field offset: 0x20
	[SerializeField]
	[Tooltip("0 - Ammo, 1 - Health, 2 - Armor")]
	private ParticleBonuse[] prefabs; //Field offset: 0x28
	private Int32[] 东三丑丗丟丟丑丘与; //Field offset: 0x30

	internal static BonusesParticlePool 丑一三丏不丞上丅万
	{
		internal get { } //Length: 286
	}

	private static BonusesParticlePool() { }

	public BonusesParticlePool() { }

	private void Awake() { }

	internal void 上丟业丂丙丆丞丄下(int 丐丄丈业丆七丆不丕, Player_move_c 一丐丈世丐世丙丙一) { }

	internal static BonusesParticlePool 丌丗丆丌不丑丝世下() { }

	private void 且丆丅业丒丙专世丙(int 丐丄丈业丆七丆不丕, out ParticleBonuse 业东丈三丑丒丗丟丏) { }

}
