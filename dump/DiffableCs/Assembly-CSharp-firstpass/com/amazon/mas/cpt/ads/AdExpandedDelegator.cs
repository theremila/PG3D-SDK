namespace com.amazon.mas.cpt.ads;

public sealed class AdExpandedDelegator : IDelegator
{
	public readonly AdExpandedDelegate responseDelegate; //Field offset: 0x10

	public AdExpandedDelegator(AdExpandedDelegate responseDelegate) { }

	public override void ExecuteError(AmazonException e) { }

	public override void ExecuteSuccess() { }

	public override void ExecuteSuccess(Dictionary<String, Object> objectDictionary) { }

}
