//Type is in global namespace

internal sealed class AccumulativeProgressScrollAnimationView : PGBehaviour
{
	[SerializeField]
	private AccumulativeProgressView _accumulativeProgressView; //Field offset: 0x50
	[SerializeField]
	private UIScrollView _scrollView; //Field offset: 0x58
	[SerializeField]
	private UIPanel _panel; //Field offset: 0x60
	[SerializeField]
	private Transform _centerPoint; //Field offset: 0x68
	[SerializeField]
	private Transform _target; //Field offset: 0x70
	[SerializeField]
	private float scrollDelta; //Field offset: 0x78

	public AccumulativeProgressScrollAnimationView() { }

	private void LateUpdate() { }

}
