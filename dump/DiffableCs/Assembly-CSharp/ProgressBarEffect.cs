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

	public void EmitDamageChunk(float 三专丏丅丒与丐丗专) { }

	public void EmitDamageChunk(float 丞丞七丕丏丌丗业三, float 丒丅丕上丘丞丘丈丘) { }

	private void Start() { }

	[ContextMenu("test")]
	public void TestEmit() { }

}
