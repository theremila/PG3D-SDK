//Type is in global namespace

public class PlayAnimationSounds : MonoBehaviour
{
	public AudioSource aSource; //Field offset: 0x20
	public AudioClip[] sounds; //Field offset: 0x28

	public PlayAnimationSounds() { }

	private void Awake() { }

	private void PlayAnimSound(int number) { }

	private void PlayAnimSoundPithced(int number) { }

}
