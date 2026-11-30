namespace com.amazon.mas.cpt.ads;

public sealed class AdLoadedDelegator : IDelegator
{
	public readonly AdLoadedDelegate responseDelegate; //Field offset: 0x10

	public AdLoadedDelegator(AdLoadedDelegate responseDelegate) { }

	public override void ExecuteError(AmazonException e) { }

	public override void ExecuteSuccess() { }

	public override void ExecuteSuccess(Dictionary<String, Object> objectDictionary) { }

}
