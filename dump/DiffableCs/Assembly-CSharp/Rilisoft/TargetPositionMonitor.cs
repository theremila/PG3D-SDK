namespace Rilisoft;

public class TargetPositionMonitor : MonoBehaviour
{
	private readonly List<Vector3> 世丏且上丌丒丟东丞; //Field offset: 0x20
	private float 专万丅且丟丕丗丟七; //Field offset: 0x28
	private int 且丂上业上丘丒丌丌; //Field offset: 0x2C
	[CompilerGenerated]
	private float <专丛上丆丕三丄丟丗>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private float <丆丏丕世丒丕丌万丞>k__BackingField; //Field offset: 0x34
	[CompilerGenerated]
	private bool <与丗且世丝丐丕不业>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private Func<Vector3> <丘丛丙丛丈与丞丁与>k__BackingField; //Field offset: 0x40

	public private Func<Vector3> 丅丗丐万丏专三业与
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private bool 与丘丝上丈丕丐丌且
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private float 丒丈丞不下下丏东七
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private float 丙丈丗丂七业万丘东
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public TargetPositionMonitor() { }

	[CompilerGenerated]
	public float get_CheckInterval() { }

	[CompilerGenerated]
	public bool get_Enabled() { }

	[CompilerGenerated]
	public float get_MinDistance() { }

	[CompilerGenerated]
	public Func<Vector3> get_TargetPositionGetter() { }

	public Vector3 GetCurrentPoint() { }

	public Vector3 GetNextPoint() { }

	public bool HasNextPoint() { }

	public void Reset() { }

	public void StartMonitoring(Func<Vector3> 丘丒与丕业丝一专业, float 丞丒七丈一丕丞与万 = 0.1, float 丂不丞丘丗丈不丈丌 = 0.1) { }

	public void StopMonitoring() { }

	private void Update() { }

	[CompilerGenerated]
	private void 丁丂丘世与丑丗三一(Func<Vector3> 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	private void 丂丑丙下丙不世七三(bool 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	private void 丅一丏丕丁不丑丁万(float 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	private void 丈不下丁丂业丛东丌(float 丞丟丟上七丗不下丐) { }

}
