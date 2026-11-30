namespace GoogleMobileAds.Common;

public class InsightsEmitter : RcsClient<Insight>
{
	private static InsightsEmitter _instance; //Field offset: 0x0

	public static InsightsEmitter Instance
	{
		 get { } //Length: 424
	}

	public InsightsEmitter() { }

	private void Awake() { }

	public override void Emit(Insight insight) { }

	public static InsightsEmitter get_Instance() { }

	protected virtual void SendBatch(List<Insight> batch) { }

}
