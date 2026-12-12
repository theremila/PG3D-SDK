namespace Rilisoft;

public class TargetPositionMonitor : MonoBehaviour
{
	private readonly List<Vector3> 丕丑丆丝丞世丞丕丞; //Field offset: 0x20
	private float 丗专丂且七世与七丒; //Field offset: 0x28
	private int 丘丑下不丒三丆世丘; //Field offset: 0x2C
	[CompilerGenerated]
	private float <丌丟万丁业丏丌丁业>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private float <三丗丒丏丒丒且世丌>k__BackingField; //Field offset: 0x34
	[CompilerGenerated]
	private bool <不丄三丂不丌丏丌三>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private Func<Vector3> <上丘下丛丂丁丏丕丕>k__BackingField; //Field offset: 0x40

	public private float 丆上丛丂且丙丄丙丄
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private Func<Vector3> 丈丂且上丈丐上丟丗
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private float 下丂丁丞下与七丐专
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private bool 丌丏不上丐世丅丏丝
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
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

	public void StartMonitoring(Func<Vector3> 业专丑丏丞丙专丝丏, float 丙丄业丁丐丛丐丄丒 = 0.1, float 三一世业丐专丒专丙 = 0.1) { }

	public void StopMonitoring() { }

	private void Update() { }

	[CompilerGenerated]
	private void 一世不丘丆丑丙丕丘(Func<Vector3> 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	private void 七不上业丙丅下下上(float 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	private void 丄丞丄一专丄丐丏专(float 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	private void 三丐上丗丝丗丅一丏(bool 丞丟丙丅下万丒丙七) { }

}
