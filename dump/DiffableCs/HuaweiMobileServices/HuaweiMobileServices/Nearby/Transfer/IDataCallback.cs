namespace HuaweiMobileServices.Nearby.Transfer;

public interface IDataCallback
{

	public void onReceived(string endpointId, Data data) { }

	public void onTransferUpdate(string endpointId, TransferStateUpdate update) { }

}
