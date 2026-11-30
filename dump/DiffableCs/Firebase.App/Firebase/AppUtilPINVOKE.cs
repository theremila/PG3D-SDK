namespace Firebase;

internal class AppUtilPINVOKE
{
	internal class SWIGExceptionHelper
	{
		internal sealed class ExceptionArgumentDelegate : MulticastDelegate
		{

			public ExceptionArgumentDelegate(object object, IntPtr method) { }

			public override void Invoke(string message, string paramName) { }

		}

		internal sealed class ExceptionDelegate : MulticastDelegate
		{

			public ExceptionDelegate(object object, IntPtr method) { }

			public override void Invoke(string message) { }

		}

		private static ExceptionDelegate applicationDelegate; //Field offset: 0x0
		private static ExceptionDelegate arithmeticDelegate; //Field offset: 0x8
		private static ExceptionDelegate divideByZeroDelegate; //Field offset: 0x10
		private static ExceptionDelegate indexOutOfRangeDelegate; //Field offset: 0x18
		private static ExceptionDelegate invalidCastDelegate; //Field offset: 0x20
		private static ExceptionDelegate invalidOperationDelegate; //Field offset: 0x28
		private static ExceptionDelegate ioDelegate; //Field offset: 0x30
		private static ExceptionDelegate nullReferenceDelegate; //Field offset: 0x38
		private static ExceptionDelegate outOfMemoryDelegate; //Field offset: 0x40
		private static ExceptionDelegate overflowDelegate; //Field offset: 0x48
		private static ExceptionDelegate systemDelegate; //Field offset: 0x50
		private static ExceptionArgumentDelegate argumentDelegate; //Field offset: 0x58
		private static ExceptionArgumentDelegate argumentNullDelegate; //Field offset: 0x60
		private static ExceptionArgumentDelegate argumentOutOfRangeDelegate; //Field offset: 0x68

		private static SWIGExceptionHelper() { }

		public SWIGExceptionHelper() { }

		[MonoPInvokeCallback(typeof(ExceptionDelegate))]
		private static void SetPendingApplicationException(string message) { }

		[MonoPInvokeCallback(typeof(ExceptionArgumentDelegate))]
		private static void SetPendingArgumentException(string message, string paramName) { }

		[MonoPInvokeCallback(typeof(ExceptionArgumentDelegate))]
		private static void SetPendingArgumentNullException(string message, string paramName) { }

		[MonoPInvokeCallback(typeof(ExceptionArgumentDelegate))]
		private static void SetPendingArgumentOutOfRangeException(string message, string paramName) { }

		[MonoPInvokeCallback(typeof(ExceptionDelegate))]
		private static void SetPendingArithmeticException(string message) { }

		[MonoPInvokeCallback(typeof(ExceptionDelegate))]
		private static void SetPendingDivideByZeroException(string message) { }

		[MonoPInvokeCallback(typeof(ExceptionDelegate))]
		private static void SetPendingIndexOutOfRangeException(string message) { }

		[MonoPInvokeCallback(typeof(ExceptionDelegate))]
		private static void SetPendingInvalidCastException(string message) { }

		[MonoPInvokeCallback(typeof(ExceptionDelegate))]
		private static void SetPendingInvalidOperationException(string message) { }

		[MonoPInvokeCallback(typeof(ExceptionDelegate))]
		private static void SetPendingIOException(string message) { }

		[MonoPInvokeCallback(typeof(ExceptionDelegate))]
		private static void SetPendingNullReferenceException(string message) { }

		[MonoPInvokeCallback(typeof(ExceptionDelegate))]
		private static void SetPendingOutOfMemoryException(string message) { }

		[MonoPInvokeCallback(typeof(ExceptionDelegate))]
		private static void SetPendingOverflowException(string message) { }

		[MonoPInvokeCallback(typeof(ExceptionDelegate))]
		private static void SetPendingSystemException(string message) { }

		public static void SWIGRegisterExceptionCallbacks_AppUtil(ExceptionDelegate applicationDelegate, ExceptionDelegate arithmeticDelegate, ExceptionDelegate divideByZeroDelegate, ExceptionDelegate indexOutOfRangeDelegate, ExceptionDelegate invalidCastDelegate, ExceptionDelegate invalidOperationDelegate, ExceptionDelegate ioDelegate, ExceptionDelegate nullReferenceDelegate, ExceptionDelegate outOfMemoryDelegate, ExceptionDelegate overflowDelegate, ExceptionDelegate systemExceptionDelegate) { }

		public static void SWIGRegisterExceptionCallbacksArgument_AppUtil(ExceptionArgumentDelegate argumentDelegate, ExceptionArgumentDelegate argumentNullDelegate, ExceptionArgumentDelegate argumentOutOfRangeDelegate) { }

	}

	internal class SWIGPendingException
	{
		[ThreadStatic]
		private static Exception pendingException; //Field offset: 0x80000000
		private static int numExceptionsPending; //Field offset: 0x0
		private static object exceptionsLock; //Field offset: 0x8

		public static bool Pending
		{
			 get { } //Length: 135
		}

		private static SWIGPendingException() { }

		public static bool get_Pending() { }

		public static Exception Retrieve() { }

		public static void Set(Exception e) { }

	}

	internal class SWIGStringHelper
	{
		internal sealed class SWIGStringDelegate : MulticastDelegate
		{

			public SWIGStringDelegate(object object, IntPtr method) { }

			public override string Invoke(string message) { }

		}

		private static SWIGStringDelegate stringDelegate; //Field offset: 0x0

		private static SWIGStringHelper() { }

		public SWIGStringHelper() { }

		[MonoPInvokeCallback(typeof(SWIGStringDelegate))]
		private static string CreateString(string cString) { }

		public static void SWIGRegisterStringCallback_AppUtil(SWIGStringDelegate stringDelegate) { }

	}

	protected static SWIGExceptionHelper swigExceptionHelper; //Field offset: 0x0
	protected static SWIGStringHelper swigStringHelper; //Field offset: 0x8

	private static AppUtilPINVOKE() { }

	public static void AppEnableLogCallback(bool jarg1) { }

	public static void CharVector_Add(HandleRef jarg1, byte jarg2) { }

	public static void CharVector_Clear(HandleRef jarg1) { }

	public static bool CharVector_Contains(HandleRef jarg1, byte jarg2) { }

	public static byte CharVector_getitem(HandleRef jarg1, int jarg2) { }

	public static byte CharVector_getitemcopy(HandleRef jarg1, int jarg2) { }

	public static int CharVector_IndexOf(HandleRef jarg1, byte jarg2) { }

	public static void CharVector_Insert(HandleRef jarg1, int jarg2, byte jarg3) { }

	public static bool CharVector_Remove(HandleRef jarg1, byte jarg2) { }

	public static void CharVector_RemoveAt(HandleRef jarg1, int jarg2) { }

	public static void CharVector_setitem(HandleRef jarg1, int jarg2, byte jarg3) { }

	public static uint CharVector_size(HandleRef jarg1) { }

	public static int CheckAndroidDependencies() { }

	public static void delete_CharVector(HandleRef jarg1) { }

	public static void delete_FutureBase(HandleRef jarg1) { }

	public static void delete_FutureString(HandleRef jarg1) { }

	public static void delete_FutureVoid(HandleRef jarg1) { }

	public static void delete_StringList(HandleRef jarg1) { }

	public static void delete_StringStringMap(HandleRef jarg1) { }

	public static void delete_Variant(HandleRef jarg1) { }

	public static void delete_VariantList(HandleRef jarg1) { }

	public static void delete_VariantVariantMap(HandleRef jarg1) { }

	public static void FirebaseApp_AppSetDefaultConfigPath(string jarg1) { }

	public static IntPtr FirebaseApp_CreateInternal__SWIG_0() { }

	public static string FirebaseApp_DefaultName_get() { }

	internal static int FirebaseApp_GetLogLevelInternal() { }

	internal static void FirebaseApp_LogHeartbeatInternal(HandleRef jarg1) { }

	public static string FirebaseApp_NameInternal_get(HandleRef jarg1) { }

	internal static void FirebaseApp_RegisterLibrariesInternal(HandleRef jarg1) { }

	internal static void FirebaseApp_ReleaseReferenceInternal(HandleRef jarg1) { }

	internal static void FirebaseApp_SetLogLevelInternal(int jarg1) { }

	public static IntPtr FixAndroidDependencies() { }

	public static int FutureBase_error(HandleRef jarg1) { }

	public static string FutureBase_error_message(HandleRef jarg1) { }

	public static int FutureBase_status(HandleRef jarg1) { }

	public static string FutureString_GetResult(HandleRef jarg1) { }

	public static void FutureString_SWIG_FreeCompletionData(IntPtr jarg1) { }

	public static IntPtr FutureString_SWIG_OnCompletion(HandleRef jarg1, SWIG_CompletionDelegate jarg2, int jarg3) { }

	public static IntPtr FutureString_SWIGUpcast(IntPtr jarg1) { }

	public static void FutureVoid_SWIG_FreeCompletionData(IntPtr jarg1) { }

	public static IntPtr FutureVoid_SWIG_OnCompletion(HandleRef jarg1, SWIG_CompletionDelegate jarg2, int jarg3) { }

	public static IntPtr FutureVoid_SWIGUpcast(IntPtr jarg1) { }

	public static bool GetEnabledAppCallbackByName(string jarg1) { }

	internal static void InitializePlayServicesInternal() { }

	public static IntPtr new_StringList__SWIG_0() { }

	public static IntPtr new_StringStringMap__SWIG_0() { }

	public static IntPtr new_VariantList__SWIG_0() { }

	public static void PollCallbacks() { }

	public static void SetEnabledAllAppCallbacks(bool jarg1) { }

	public static void SetEnabledAppCallbackByName(string jarg1, bool jarg2) { }

	public static void SetLogFunction(LogMessageDelegate jarg1) { }

	public static void StringList_Add(HandleRef jarg1, string jarg2) { }

	public static void StringList_Clear(HandleRef jarg1) { }

	public static bool StringList_Contains(HandleRef jarg1, string jarg2) { }

	public static string StringList_getitem(HandleRef jarg1, int jarg2) { }

	public static string StringList_getitemcopy(HandleRef jarg1, int jarg2) { }

	public static int StringList_IndexOf(HandleRef jarg1, string jarg2) { }

	public static void StringList_Insert(HandleRef jarg1, int jarg2, string jarg3) { }

	public static bool StringList_Remove(HandleRef jarg1, string jarg2) { }

	public static void StringList_RemoveAt(HandleRef jarg1, int jarg2) { }

	public static void StringList_setitem(HandleRef jarg1, int jarg2, string jarg3) { }

	public static uint StringList_size(HandleRef jarg1) { }

	public static void StringStringMap_Add(HandleRef jarg1, string jarg2, string jarg3) { }

	public static void StringStringMap_Clear(HandleRef jarg1) { }

	public static bool StringStringMap_ContainsKey(HandleRef jarg1, string jarg2) { }

	public static IntPtr StringStringMap_create_iterator_begin(HandleRef jarg1) { }

	public static void StringStringMap_destroy_iterator(HandleRef jarg1, IntPtr jarg2) { }

	public static string StringStringMap_get_next_key(HandleRef jarg1, IntPtr jarg2) { }

	public static string StringStringMap_getitem(HandleRef jarg1, string jarg2) { }

	public static bool StringStringMap_Remove(HandleRef jarg1, string jarg2) { }

	public static void StringStringMap_setitem(HandleRef jarg1, string jarg2, string jarg3) { }

	public static uint StringStringMap_size(HandleRef jarg1) { }

	internal static void TerminatePlayServicesInternal() { }

	public static IntPtr Variant_EmptyMap() { }

	public static IntPtr Variant_EmptyMutableBlob(uint jarg1) { }

	public static IntPtr Variant_EmptyVector() { }

	public static IntPtr Variant_FromBool(bool jarg1) { }

	public static IntPtr Variant_FromDouble(double jarg1) { }

	public static IntPtr Variant_FromInt64(long jarg1) { }

	public static IntPtr Variant_FromString(string jarg1) { }

	public static IntPtr Variant_map__SWIG_0(HandleRef jarg1) { }

	public static IntPtr Variant_Null() { }

	public static IntPtr Variant_untyped_mutable_blob_data(HandleRef jarg1) { }

	public static IntPtr Variant_vector__SWIG_0(HandleRef jarg1) { }

	public static void VariantList_Add(HandleRef jarg1, HandleRef jarg2) { }

	public static IntPtr VariantList_getitem(HandleRef jarg1, int jarg2) { }

	public static uint VariantList_size(HandleRef jarg1) { }

	public static void VariantVariantMap_Add(HandleRef jarg1, HandleRef jarg2, HandleRef jarg3) { }

	public static void VariantVariantMap_Clear(HandleRef jarg1) { }

	public static bool VariantVariantMap_ContainsKey(HandleRef jarg1, HandleRef jarg2) { }

	public static IntPtr VariantVariantMap_create_iterator_begin(HandleRef jarg1) { }

	public static void VariantVariantMap_destroy_iterator(HandleRef jarg1, IntPtr jarg2) { }

	public static IntPtr VariantVariantMap_get_next_key(HandleRef jarg1, IntPtr jarg2) { }

	public static IntPtr VariantVariantMap_getitem(HandleRef jarg1, HandleRef jarg2) { }

	public static bool VariantVariantMap_Remove(HandleRef jarg1, HandleRef jarg2) { }

	public static void VariantVariantMap_setitem(HandleRef jarg1, HandleRef jarg2, HandleRef jarg3) { }

	public static uint VariantVariantMap_size(HandleRef jarg1) { }

}
