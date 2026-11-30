namespace HuaweiMobileServices.Nearby.Transfer;

public class TransferEngine : JavaObjectWrapper
{
	private static AndroidJavaClass androidJavaClass; //Field offset: 0x0

	public static int MAX_SIZE_DATA
	{
		 get { } //Length: 130
	}

	private static TransferEngine() { }

	public TransferEngine(AndroidJavaObject javaObject) { }

	public ITask<Void> CancelDataTransfer(long dataId) { }

	public static int get_MAX_SIZE_DATA() { }

	public ITask<Void> SendData(string endpointId, Data data) { }

	public ITask<Void> SendData(List<String> endpointIds, Data data) { }

}
