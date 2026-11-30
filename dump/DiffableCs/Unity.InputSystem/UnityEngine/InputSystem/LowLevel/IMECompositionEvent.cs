namespace UnityEngine.InputSystem.LowLevel;

public struct IMECompositionEvent : IInputEventTypeInfo
{
	internal const int kIMECharBufferSize; //Field offset: 0x0
	public const int Type; //Field offset: 0x0
	public InputEvent baseEvent; //Field offset: 0x0
	public IMECompositionString compositionString; //Field offset: 0x14

	public override FourCC typeStatic
	{
		 get { } //Length: 6
	}

	public static IMECompositionEvent Create(int deviceId, string compositionString, double time) { }

	public override FourCC get_typeStatic() { }

}
