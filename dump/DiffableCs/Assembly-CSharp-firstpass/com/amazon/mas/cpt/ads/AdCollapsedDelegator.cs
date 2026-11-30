namespace com.amazon.mas.cpt.ads;

public sealed class AdCollapsedDelegator : IDelegator
{
	public readonly AdCollapsedDelegate responseDelegate; //Field offset: 0x10

	public AdCollapsedDelegator(AdCollapsedDelegate responseDelegate) { }

	public override void ExecuteError(AmazonException e) { }

	public override void ExecuteSuccess() { }

	public override void ExecuteSuccess(Dictionary<String, Object> objectDictionary) { }

}
