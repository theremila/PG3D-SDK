namespace UnityEngine.Purchasing.Stores;

[NullableContext(1)]
internal interface ILinkOutSessionIdProvider
{

	public Task<String> GetLinkOutSessionId(IPlayerData playerData, Func<DeviceInfo> deviceInfoFactory) { }

}
