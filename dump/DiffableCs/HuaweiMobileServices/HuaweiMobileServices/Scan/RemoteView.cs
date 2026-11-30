namespace HuaweiMobileServices.Scan;

internal class RemoteView : JavaObjectWrapper
{
	internal class Builder : JavaObjectWrapper
	{
		private static readonly AndroidJavaClass sJavaClass; //Field offset: 0x0

		private static Builder() { }

		public Builder(AndroidJavaObject javaObject) { }

		public Builder() { }

		public RemoteView Build() { }

		public Builder EnableReturnBitmap() { }

		public Builder SetBoundingBox(Rect rect) { }

		public Builder SetContext() { }

		public Builder SetContinuouslyScan(bool continuouslyScan) { }

		public Builder SetFormat(int format) { }

	}

	private static readonly AndroidJavaClass sJavaClass; //Field offset: 0x0

	public bool GetLightStatus
	{
		 get { } //Length: 103
	}

	public bool SwitchLight
	{
		 get { } //Length: 103
	}

	private static RemoteView() { }

	public RemoteView(AndroidJavaObject javaObject) { }

	public RemoteView() { }

	public bool get_GetLightStatus() { }

	public bool get_SwitchLight() { }

	public void OnDestroy() { }

	public void OnEvent(Bundle androidBundle) { }

	public void OnPause() { }

	public void OnResume() { }

	public void OnStart() { }

	public void OnStop() { }

	public void PauseContinuouslyScan() { }

	public void ResumeContinuouslyScan() { }

	public void SetOnLightVisibleCallback(OnLightVisibleCallBackWrapper onLightVisibleCallBack) { }

	public void SetOnResultCallback(OnResultCallbackWrapper onResultCallback) { }

}
