//Type is in global namespace

public class ProgressBarEffect : MonoBehaviour
{
	[Header("Progress Bar Settings")]
	public Transform minPosition; //Field offset: 0x20
	public Transform maxPosition; //Field offset: 0x28
	public float testVal; //Field offset: 0x30
	public float testValmax; //Field offset: 0x34
	public HealthBarByMeshRenderer HealthBarByMeshRenderer; //Field offset: 0x38
	[Header("Particle System Reference")]
	public ParticleSystem particleSystem; //Field offset: 0x40
	public float currentMax; //Field offset: 0x48

	public ProgressBarEffect() { }

	public void EmitDamageChunk(float 下业丟三专三与丂丏) { }

	public void EmitDamageChunk(float 下上不三丞丄丒东一, float 丝七丙丈丄丒丌世丞) { }

	private void Start() { }

	[ContextMenu("test")]
	public void TestEmit() { }

}
