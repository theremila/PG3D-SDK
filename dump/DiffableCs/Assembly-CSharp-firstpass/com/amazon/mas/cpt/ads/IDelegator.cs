namespace com.amazon.mas.cpt.ads;

public interface IDelegator
{

	public void ExecuteError(AmazonException e) { }

	public void ExecuteSuccess(Dictionary<String, Object> objDict) { }

	public void ExecuteSuccess() { }

}
