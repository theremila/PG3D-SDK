//Type is in global namespace

public class PeriodicBlinkerBehavior : PGBehaviour
{
	internal class ColoringParams
	{
		public Renderer Target; //Field offset: 0x10
		public Color Max; //Field offset: 0x18
		public Color Min; //Field offset: 0x28
		[Tooltip("сколько времени в секундах занимает смена цвета от min до max и от max до min")]
		public float ScaleDuration; //Field offset: 0x38
		[Tooltip("сколько времени в секундах проходит до начала цикла")]
		public float StartScaleDelay; //Field offset: 0x3C
		[Tooltip("сколько времени в секундах объект находится в Max color, прежде чем начнет скейлится обратно")]
		public float MaxScaleDelay; //Field offset: 0x40

		public ColoringParams() { }

	}

	private static readonly int 丝与丅上专丝与丒丐; //Field offset: 0x0
	[SerializeField]
	private ColoringParams[] transforms; //Field offset: 0x50
	private Single[] 丘东下丕丐东不下世; //Field offset: 0x58

	private static PeriodicBlinkerBehavior() { }

	public PeriodicBlinkerBehavior() { }

	private void OnValidate() { }

	private void Start() { }

	private void Update() { }

	private void 丌丟丒丅丛下丌丞丂() { }

}
