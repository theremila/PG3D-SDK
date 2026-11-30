namespace PGCompany;

public class TutorialHintUiSettings : ScriptableObject
{
	[Header("Смещение текстовой подсказки относительно центра элемента, куда она указывает")]
	public Vector3 offset; //Field offset: 0x18
	[Header("Смещение загруженного ресурса относительно центра элемента")]
	public Vector3 resourceOffset; //Field offset: 0x24
	[Header("Смещение стрелочки относительно её точки привязки")]
	public Vector2 arrowOffset; //Field offset: 0x30
	public 东不东丟丘丅丌丝丑 arrowPosition; //Field offset: 0x38

	public TutorialHintUiSettings() { }

}
