namespace UnityEngine.Purchasing;

[NullableContext(1)]
internal interface IPurchaseEventEmitter
{

	public void SendPurchaseFailedEvent(FailedOrder order) { }

	public void SendPurchaseFulfilledEvent(ConfirmedOrder order, IPurchaseFulfilledPayload payload) { }

	public void SendPurchaseIntentStartEvent(ICart cart) { }

	public void SendPurchasePaidEvent(PendingOrder order, IPurchaseFulfilledPayload payload) { }

}
