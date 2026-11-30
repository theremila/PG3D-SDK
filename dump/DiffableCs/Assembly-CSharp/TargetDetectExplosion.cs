//Type is in global namespace

public class TargetDetectExplosion : MonoBehaviour
{
	private bool 下丌世丒丆丘丏丞丆; //Field offset: 0x20
	[Header("Detect settings")]
	public float durationBeforeExplosion; //Field offset: 0x24
	[SerializeField]
	internal DamagedExplosionObject explosionScript; //Field offset: 0x28

	public TargetDetectExplosion() { }

	private void Awake() { }

	private void OnTargetEnter() { }

	private void OnTriggerEnter(Collider 丌世丏丗丒业丙丘丙) { }

	private bool 专东丌丁丗三丂丝上(Transform 丄下丐丆下下丗三丗) { }

}
