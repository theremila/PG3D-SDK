namespace PGCompany.GameModeHub;

internal sealed class TournamentResultsAppearAnimation : MonoBehaviour
{
	private sealed class RevealStep
	{
		[SerializeField]
		internal UIWidget Target; //Field offset: 0x10
		[SerializeField]
		internal float Start; //Field offset: 0x18
		[SerializeField]
		internal float Duration; //Field offset: 0x1C
		[SerializeField]
		internal float Offset; //Field offset: 0x20
		[SerializeField]
		internal MonoBehaviour CountUp; //Field offset: 0x28
		[SerializeField]
		internal float CountDuration; //Field offset: 0x30
		internal Vector3 RestPosition; //Field offset: 0x34
		internal float RestAlpha; //Field offset: 0x40
		internal bool IsCountStarted; //Field offset: 0x44

		public RevealStep() { }

	}

	[SerializeField]
	private float _startDelay; //Field offset: 0x20
	[SerializeField]
	private float _readHold; //Field offset: 0x24
	[SerializeField]
	private RevealStep[] _steps; //Field offset: 0x28
	private float 丞丄丌丌与丝七丟丁; //Field offset: 0x30
	private float 东丁丕丅丏丕且丑丁; //Field offset: 0x34
	private bool 不万丏丞丞丙丞世且; //Field offset: 0x38
	private bool 东不三丞专丐丙丙业; //Field offset: 0x39

	internal bool 丞丐下丟不丐丕一丄
	{
		internal get { } //Length: 5
	}

	public TournamentResultsAppearAnimation() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void Update() { }

	private void 丄丄丘丗丆业上专丐(float 丏一丒上丛丝丏三丌) { }

	private void 丄丐丏丗丞丘上丙三(float 丏一丒上丛丝丏三丌) { }

	private void 丄丞丌丅丆丘丂上丕() { }

	internal bool 业丝世丈丑世一三丂() { }

	internal void 东万三丄丐丘丈丂丗() { }

}
