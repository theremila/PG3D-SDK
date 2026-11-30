namespace HuaweiMobileServices.Game;

public interface IEventsClient
{

	public ITask<IList`1<Event>> GetEventList(bool paramBoolean) { }

	public ITask<IList`1<Event>> GetEventListByIds(bool paramBoolean, String[] paramVarArgs) { }

	public void Grow(string aString, int aInt) { }

}
