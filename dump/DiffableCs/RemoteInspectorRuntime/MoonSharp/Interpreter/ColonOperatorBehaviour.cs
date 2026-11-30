namespace MoonSharp.Interpreter;

internal enum ColonOperatorBehaviour : int
{
	TreatAsDot = 0,
	TreatAsDotOnUserData = 1,
	TreatAsColon = 2,
}
