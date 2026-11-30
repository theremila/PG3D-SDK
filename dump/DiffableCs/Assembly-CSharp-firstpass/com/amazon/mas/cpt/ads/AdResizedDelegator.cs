namespace com.amazon.mas.cpt.ads;

public sealed class AdResizedDelegator : IDelegator
{
	public readonly AdResizedDelegate responseDelegate; //Field offset: 0x10

	public AdResizedDelegator(AdResizedDelegate responseDelegate) { }

	public override void ExecuteError(AmazonException e) { }

	public override void ExecuteSuccess() { }

	public override void ExecuteSuccess(Dictionary<String, Object> objectDictionary) { }

}
