//Type is in global namespace

public class ParticleStacks : MonoBehaviour
{
	internal class NamedParticleStack
	{
		public string name; //Field offset: 0x10
		public ParticleStackController stack; //Field offset: 0x18

		public NamedParticleStack() { }

	}

	internal static ParticleStacks 下万丝丛业丁一丕丁; //Field offset: 0x0
	public ParticleStackController fireStack; //Field offset: 0x20
	public ParticleStackController lightningStack; //Field offset: 0x28
	public ParticleStackController charmStack; //Field offset: 0x30
	public HitStackController hitStack; //Field offset: 0x38
	public HitStackController poisonHitStack; //Field offset: 0x40
	public HitStackController resistStack; //Field offset: 0x48
	public HitStackController criticalHitStack; //Field offset: 0x50
	public HitStackController bleedHitStack; //Field offset: 0x58
	public HitStackController jumpDustStack; //Field offset: 0x60
	public HitStackController moduleResistStack; //Field offset: 0x68
	public GameObject dragonPrefab; //Field offset: 0x70
	public NamedParticleStack[] customStacks; //Field offset: 0x78
	private Dictionary<String, ParticleStackController> 专且丐丗不丟一七三; //Field offset: 0x80

	public ParticleStacks() { }

	private void Awake() { }

	private void OnDestroy() { }

	internal ParticleStackController 丛丅丛万丆丟丏不上(string 丐下丄丆丏世丁一一) { }

}
