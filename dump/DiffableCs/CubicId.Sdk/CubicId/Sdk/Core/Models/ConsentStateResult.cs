namespace CubicId.Sdk.Core.Models;

public struct ConsentStateResult
{
	private readonly bool _isKnown; //Field offset: 0x0
	private readonly ConsentState _state; //Field offset: 0x1
	private readonly string _unknownReason; //Field offset: 0x8

	public bool IsKnown
	{
		 get { } //Length: 4
	}

	public ConsentState State
	{
		 get { } //Length: 4
	}

	public string UnknownReason
	{
		 get { } //Length: 5
	}

	private ConsentStateResult(bool isKnown, ConsentState state, string unknownReason) { }

	public bool get_IsKnown() { }

	public ConsentState get_State() { }

	public string get_UnknownReason() { }

	public bool IsEnabled(CubicIdConsentKind kind) { }

	public static ConsentStateResult Known(ConsentState state) { }

	public static ConsentStateResult Unknown(string reason) { }

}
