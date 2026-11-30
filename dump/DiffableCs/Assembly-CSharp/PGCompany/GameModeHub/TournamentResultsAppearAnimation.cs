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
	private float 丏丒与专一万丌与丕; //Field offset: 0x30
	private float 丂丕丈丝七丌丟业丟; //Field offset: 0x34
	private bool 丈丌丄丟下七丙丆业; //Field offset: 0x38
	private bool 丁丕丞一丕与不丒丌; //Field offset: 0x39

	internal bool 丗丑丁丑丏万丙丝上
	{
		internal get { } //Length: 5
	}

	public TournamentResultsAppearAnimation() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void Update() { }

	internal void 七业东丝业与丐丛专() { }

	private void 丑丝不丒丁下不下一(float 与丒丘一丌不万万丘) { }

	internal bool 且丘丞丈丑丛丘丘七() { }

	private void 丕上丆丘丐世一丝业() { }

	private void 世下上丕七七与东丌(float 与丒丘一丌不万万丘) { }

}
