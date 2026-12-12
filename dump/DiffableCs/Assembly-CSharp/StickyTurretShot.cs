//Type is in global namespace

internal sealed class StickyTurretShot : PGBehaviour
{
	[Header("Laser settings")]
	[SerializeField]
	private AudioClip shotClip; //Field offset: 0x50
	[SerializeField]
	private Transform shotPoint; //Field offset: 0x58
	[SerializeField]
	private GameObject[] gunFlashes; //Field offset: 0x60
	[SerializeField]
	private ParticleSystem gunParticle; //Field offset: 0x68
	[SerializeField]
	private string rayName; //Field offset: 0x70
	[SerializeField]
	private AudioSource audioSource; //Field offset: 0x78

	public StickyTurretShot() { }

	private void Awake() { }

	private void 丁丌丝丘丈丑丑一且(世一世丝三丅丗东丏 丈丟丝丙上丒丙丅丏, float 上三丏丁丅下丝上专, 世一世丝三丅丗东丏 丌丑丒专且上丙丝丂, string 丗丌丒丛丝丏上丘丕) { }

	internal void 丝丁世丘世上七丙丑(Transform 上世业且丁丝且丆丘, float 上三丏丁丅下丝上专, 世一世丝三丅丗东丏 丌丑丒专且上丙丝丂, string 丗丌丒丛丝丏上丘丕, bool 丘丌三丝丆丙一专丈) { }

}
