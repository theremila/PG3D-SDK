//Type is in global namespace

public class PlayerMovementsSoundsController : MonoBehaviour
{
	[SerializeField]
	private FirstPersonControlSharp playerControl; //Field offset: 0x20
	[SerializeField]
	private PlayerAnimationWrapper animationWrapper; //Field offset: 0x28
	[SerializeField]
	private AudioClip[] stepWalkAudioClips; //Field offset: 0x30
	[SerializeField]
	private AudioClip[] stepWalkMonsterAudioClips; //Field offset: 0x38
	[SerializeField]
	private AudioClip[] stepWalkCrewAudioClips; //Field offset: 0x40
	[SerializeField]
	private AudioClip[] stepWaterAudioClips; //Field offset: 0x48
	[SerializeField]
	private AudioClip[] stepCrouchAudioClips; //Field offset: 0x50
	[SerializeField]
	private AudioClip walkMechBearAudioClip; //Field offset: 0x58
	[SerializeField]
	private float stepWalkSoundTimeoutModifierBySpeed; //Field offset: 0x60
	private 丅东专一丗丝丄丈丐 业三上丟丒丈丐不丁; //Field offset: 0x64
	private 丅东专一丗丝丄丈丐 丆万东丂丐丟丌业与; //Field offset: 0x68
	private float 丅丏丏丞万业业专丄; //Field offset: 0x6C
	private int 丝丒下业下与丁七丘; //Field offset: 0x70
	private bool 丙丂丁七下丞下丘且; //Field offset: 0x74

	public AudioClip 下丐与不丂下丟丏业
	{
		 get { } //Length: 223
	}

	public PlayerMovementsSoundsController() { }

	private void Awake() { }

	public AudioClip get_walkMechAudio() { }

	private void Update() { }

	internal void 丁三丑丝丌丘业丌七() { }

	private AudioClip 丄与三与上丞丏丒专(AudioClip[] 丅丁不丆丞下丝上丛, ref int 丄丁丐三七专专万丑) { }

}
