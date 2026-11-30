//Type is in global namespace

internal interface IBrowserRender
{

	public IBrowserCommand GetScreenshot(Action<Byte[]> callback = null) { }

	public IBrowserCommand SetViewport(int Width, int Height, Action<Int32, Int32> callback = null) { }

}
