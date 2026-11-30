//Type is in global namespace

internal class VehicleSoundParameters : MonoBehaviour
{
	public AudioClip engineStart; //Field offset: 0x20
	public AudioClip engineOn; //Field offset: 0x28
	public AudioClip engineStop; //Field offset: 0x30
	public AudioClip bump; //Field offset: 0x38
	public AudioClip gear; //Field offset: 0x40
	public AudioClip fire; //Field offset: 0x48
	public AudioClip horn; //Field offset: 0x50
	public AudioClip[] carHitSound; //Field offset: 0x58

	public VehicleSoundParameters() { }

}
