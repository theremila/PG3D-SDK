namespace UnityEngine;

[NativeConditional("ENABLE_ONSCREEN_KEYBOARD")]
[NativeHeader("Runtime/Input/KeyboardOnScreen.h")]
[NativeHeader("Runtime/Export/TouchScreenKeyboard/TouchScreenKeyboard.bindings.h")]
public class TouchScreenKeyboard
{
	public static class BindingsMarshaller
	{

		public static IntPtr ConvertToNative(TouchScreenKeyboard touchScreenKeyboard) { }

	}

	internal enum InputFieldAppearance : int
	{
		Customizable = 0,
		AlwaysVisible = 1,
		AlwaysHidden = 2,
	}

	internal enum Status : int
	{
		Visible = 0,
		Done = 1,
		Canceled = 2,
		LostFocus = 3,
	}

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private static bool <disableInPlaceEditing>k__BackingField; //Field offset: 0x0
	internal IntPtr m_Ptr; //Field offset: 0x10

	public bool active
	{
		[NativeName("IsActive")]
		 get { } //Length: 82
		[NativeName("SetActive")]
		 set { } //Length: 92
	}

	[NativeConditional("ENABLE_ONSCREEN_KEYBOARD", "RectT<float>()")]
	public static Rect area
	{
		[NativeName("GetRect")]
		 get { } //Length: 60
	}

	public bool canGetSelection
	{
		[NativeName("CanGetSelection")]
		 get { } //Length: 82
	}

	public bool canSetSelection
	{
		[NativeName("CanSetSelection")]
		 get { } //Length: 82
	}

	public int characterLimit
	{
		[NativeName("SetCharacterLimit")]
		 set { } //Length: 89
	}

	internal static bool disableInPlaceEditing
	{
		[CompilerGenerated]
		internal get { } //Length: 54
	}

	[Obsolete("Property done is deprecated, use status instead")]
	public bool done
	{
		 get { } //Length: 52
	}

	public static bool hideInput
	{
		[NativeName("SetInputHidden")]
		 set { } //Length: 51
	}

	public static InputFieldAppearance inputFieldAppearance
	{
		[NativeName("GetInputFieldAppearance")]
		 get { } //Length: 42
	}

	public static bool isInPlaceEditingAllowed
	{
		 get { } //Length: 96
	}

	public static bool isSupported
	{
		 get { } //Length: 131
	}

	public RangeInt selection
	{
		 get { } //Length: 66
		 set { } //Length: 287
	}

	public Status status
	{
		[NativeName("GetKeyboardStatus")]
		 get { } //Length: 82
	}

	public string text
	{
		[NativeName("GetText")]
		 get { } //Length: 163
		[NativeName("SetText")]
		 set { } //Length: 400
	}

	public static bool visible
	{
		[NativeName("IsVisible")]
		 get { } //Length: 42
	}

	[Obsolete("Property wasCanceled is deprecated, use status instead.")]
	public bool wasCanceled
	{
		 get { } //Length: 52
	}

	public TouchScreenKeyboard(string text, TouchScreenKeyboardType keyboardType, bool autocorrection, bool multiline, bool secure, bool alert, string textPlaceholder, int characterLimit) { }

	private void Destroy() { }

	protected virtual void Finalize() { }

	[NativeName("IsActive")]
	public bool get_active() { }

	private static bool get_active_Injected(IntPtr _unity_self) { }

	[NativeName("GetRect")]
	public static Rect get_area() { }

	private static void get_area_Injected(out Rect ret) { }

	[NativeName("CanGetSelection")]
	public bool get_canGetSelection() { }

	private static bool get_canGetSelection_Injected(IntPtr _unity_self) { }

	[NativeName("CanSetSelection")]
	public bool get_canSetSelection() { }

	private static bool get_canSetSelection_Injected(IntPtr _unity_self) { }

	[CompilerGenerated]
	internal static bool get_disableInPlaceEditing() { }

	public bool get_done() { }

	[NativeName("GetInputFieldAppearance")]
	public static InputFieldAppearance get_inputFieldAppearance() { }

	public static bool get_isInPlaceEditingAllowed() { }

	public static bool get_isSupported() { }

	public RangeInt get_selection() { }

	[NativeName("GetKeyboardStatus")]
	public Status get_status() { }

	private static Status get_status_Injected(IntPtr _unity_self) { }

	[NativeName("GetText")]
	public string get_text() { }

	private static void get_text_Injected(IntPtr _unity_self, out ManagedSpanWrapper ret) { }

	[NativeName("IsVisible")]
	public static bool get_visible() { }

	public bool get_wasCanceled() { }

	[FreeFunction("TouchScreenKeyboard_GetDone")]
	private static bool GetDone(IntPtr ptr) { }

	private static void GetSelection(out int start, out int length) { }

	[FreeFunction("TouchScreenKeyboard_GetWasCanceled")]
	private static bool GetWasCanceled(IntPtr ptr) { }

	[FreeFunction("TouchScreenKeyboard_Destroy", IsThreadSafe = True)]
	private static void Internal_Destroy(IntPtr ptr) { }

	private static bool IsInPlaceEditingAllowed() { }

	public static TouchScreenKeyboard Open(string text, TouchScreenKeyboardType keyboardType, bool autocorrection, bool multiline, bool secure, bool alert, string textPlaceholder, int characterLimit) { }

	[ExcludeFromDocs]
	public static TouchScreenKeyboard Open(string text, TouchScreenKeyboardType keyboardType, bool autocorrection, bool multiline) { }

	[ExcludeFromDocs]
	public static TouchScreenKeyboard Open(string text, TouchScreenKeyboardType keyboardType, bool autocorrection) { }

	[ExcludeFromDocs]
	public static TouchScreenKeyboard Open(string text, TouchScreenKeyboardType keyboardType, bool autocorrection, bool multiline, bool secure) { }

	[NativeName("SetActive")]
	public void set_active(bool value) { }

	private static void set_active_Injected(IntPtr _unity_self, bool value) { }

	[NativeName("SetCharacterLimit")]
	public void set_characterLimit(int value) { }

	private static void set_characterLimit_Injected(IntPtr _unity_self, int value) { }

	[NativeName("SetInputHidden")]
	public static void set_hideInput(bool value) { }

	public void set_selection(RangeInt value) { }

	[NativeName("SetText")]
	public void set_text(string value) { }

	private static void set_text_Injected(IntPtr _unity_self, ref ManagedSpanWrapper value) { }

	private static void SetSelection(int start, int length) { }

	[FreeFunction("TouchScreenKeyboard_InternalConstructorHelper")]
	private static IntPtr TouchScreenKeyboard_InternalConstructorHelper(ref TouchScreenKeyboard_InternalConstructorHelperArguments arguments, string text, string textPlaceholder) { }

	private static IntPtr TouchScreenKeyboard_InternalConstructorHelper_Injected(ref TouchScreenKeyboard_InternalConstructorHelperArguments arguments, ref ManagedSpanWrapper text, ref ManagedSpanWrapper textPlaceholder) { }

}
