namespace CubicId.Sdk.UI.Locale;

public class CubicLocalizeString : LocalizeStringEvent
{
	private const string ProjectNameVariable; //Field offset: 0x0
	private const string ProjectNamePlaceholder; //Field offset: 0x0

	public CubicLocalizeString() { }

	private void Awake() { }

	private void InitializeProjectNameVariable() { }

	protected virtual void UpdateString(string value) { }

	internal static string WithProjectName(string text, string projectName) { }

}
