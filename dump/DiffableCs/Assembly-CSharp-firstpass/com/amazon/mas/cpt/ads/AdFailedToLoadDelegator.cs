namespace com.amazon.mas.cpt.ads;

public sealed class AdFailedToLoadDelegator : IDelegator
{
	public readonly AdFailedToLoadDelegate responseDelegate; //Field offset: 0x10

	public AdFailedToLoadDelegator(AdFailedToLoadDelegate responseDelegate) { }

	public override void ExecuteError(AmazonException e) { }

	public override void ExecuteSuccess() { }

	public override void ExecuteSuccess(Dictionary<String, Object> objectDictionary) { }

}
