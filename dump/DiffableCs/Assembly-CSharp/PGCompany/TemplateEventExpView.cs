namespace PGCompany;

[Obsolete("Не использовать это отображение оптыа, оно выводит опыт только одного ивента")]
internal sealed class TemplateEventExpView : PGBehaviour
{
	[SerializeField]
	private SimpleItemView _simpleItemView; //Field offset: 0x50

	public TemplateEventExpView() { }

	private void OnEnable() { }

}
