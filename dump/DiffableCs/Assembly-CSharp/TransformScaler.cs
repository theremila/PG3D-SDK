//Type is in global namespace

[ExecuteInEditMode]
internal sealed class TransformScaler : PGBehaviour
{
	internal class ScalingParams
	{
		public Transform Target; //Field offset: 0x10
		public Vector3 Max; //Field offset: 0x18
		public Vector3 Min; //Field offset: 0x24
		[Tooltip("сколько времени в секундах занимает скейл от min до max и от max до min")]
		public float ScaleDuration; //Field offset: 0x30
		[Tooltip("сколько времени в секундах проходит до начала цикла")]
		public float StartScaleDelay; //Field offset: 0x34
		[Tooltip("сколько времени в секундах объект находится в Max scale, прежде чем начнет скейлится обратно")]
		public float MaxScaleDelay; //Field offset: 0x38

		public ScalingParams() { }

	}

	[SerializeField]
	private ScalingParams[] transforms; //Field offset: 0x50
	private Single[] 丘东下丕丐东不下世; //Field offset: 0x58

	public TransformScaler() { }

	private void OnValidate() { }

	private void Start() { }

	private void Update() { }

	private void 丌丟丒丅丛下丌丞丂() { }

}
