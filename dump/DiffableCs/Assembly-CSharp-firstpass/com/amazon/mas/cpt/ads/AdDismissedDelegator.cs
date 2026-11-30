namespace com.amazon.mas.cpt.ads;

public sealed class AdDismissedDelegator : IDelegator
{
	public readonly AdDismissedDelegate responseDelegate; //Field offset: 0x10

	public AdDismissedDelegator(AdDismissedDelegate responseDelegate) { }

	public override void ExecuteError(AmazonException e) { }

	public override void ExecuteSuccess() { }

	public override void ExecuteSuccess(Dictionary<String, Object> objectDictionary) { }

}
