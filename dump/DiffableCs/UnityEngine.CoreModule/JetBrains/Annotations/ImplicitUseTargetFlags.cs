namespace JetBrains.Annotations;

[Flags]
public enum ImplicitUseTargetFlags : int
{
	Default = 1,
	Itself = 1,
	Members = 2,
	WithMembers = 3,
}
