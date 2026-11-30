namespace HuaweiMobileServices.Game;

internal class EventsClientWrapper : JavaObjectWrapper, IEventsClient
{

	public EventsClientWrapper(AndroidJavaObject javaObject) { }

	public override ITask<IList`1<Event>> GetEventList(bool paramBoolean) { }

	public override ITask<IList`1<Event>> GetEventListByIds(bool paramBoolean, String[] paramVarArgs) { }

	public override void Grow(string aString, int aInt) { }

}
