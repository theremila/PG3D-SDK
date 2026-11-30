namespace UnityEngine.Purchasing.PaymentProviderService.Models;

[DataContract(Name = "InitiatePaymentProviderOrder400ResponseOneOf")]
[JsonConverter(typeof(InitiatePaymentProviderOrder400ResponseOneOfJsonConverter))]
[Preserve]
internal class InitiatePaymentProviderOrder400ResponseOneOf : IOneOf
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"ActualObject", "ActualType"})]
		public static Func<ValueTuple`2<Object, Type>, Type> <>9__13_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal Type <DeserializeIntoActualObject>b__13_0(ValueTuple<Object, Type> p) { }

	}

	private static Dictionary<String, Type> TypeLookup; //Field offset: 0x0
	private static List<Type> PossibleTypes; //Field offset: 0x8
	[CompilerGenerated]
	private readonly object <Value>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly Type <Type>k__BackingField; //Field offset: 0x18

	public override Type Type
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	private static InitiatePaymentProviderOrder400ResponseOneOf() { }

	public InitiatePaymentProviderOrder400ResponseOneOf(object value, Type type) { }

	private static InitiatePaymentProviderOrder400ResponseOneOf DeserializeIntoActualObject(string discriminatorValue, string jsonString) { }

	private static InitiatePaymentProviderOrder400ResponseOneOf DeserializeIntoActualObject(string jsonString) { }

	public static InitiatePaymentProviderOrder400ResponseOneOf FromJson(string jsonString) { }

	[CompilerGenerated]
	public override Type get_Type() { }

	private static Type GetConcreteType(string type) { }

}
