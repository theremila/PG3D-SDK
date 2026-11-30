//Type is in global namespace

internal interface IBrowserQuery
{

	public IBrowserCommand RunQuery(string script, Action callback = null) { }

}
