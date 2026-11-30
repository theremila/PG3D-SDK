//Type is in global namespace

public class Sounds : MonoBehaviour
{
	public AudioClip hurt; //Field offset: 0x20
	public AudioClip voice; //Field offset: 0x28
	public AudioClip bite; //Field offset: 0x30
	public AudioClip death; //Field offset: 0x38
	public float notAttackingSpeed; //Field offset: 0x40
	public float attackingSpeed; //Field offset: 0x44
	public float health; //Field offset: 0x48
	public float attackDistance; //Field offset: 0x4C
	public float timeToHit; //Field offset: 0x50
	public float detectRadius; //Field offset: 0x54
	public int damagePerHit; //Field offset: 0x58
	public int scorePerKill; //Field offset: 0x5C
	public Single[] attackingSpeedRandomRange; //Field offset: 0x60

	public Sounds() { }

}
