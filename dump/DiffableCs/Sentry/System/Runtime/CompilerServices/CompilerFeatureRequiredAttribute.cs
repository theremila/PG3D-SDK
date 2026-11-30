namespace System.Runtime.CompilerServices;

[AttributeUsage(AttributeTargets::All (32767), AllowMultiple = True, Inherited = False)]
[DebuggerNonUserCode]
[Description("https://learn.microsoft.com/en-us/dotnet/api/system.runtime.compilerservices.compilerfeaturerequiredattribute")]
[ExcludeFromCodeCoverage]
internal sealed class CompilerFeatureRequiredAttribute : Attribute
{
	[CompilerGenerated]
	private readonly string <FeatureName>k__BackingField; //Field offset: 0x10

	public CompilerFeatureRequiredAttribute(string featureName) { }

}
