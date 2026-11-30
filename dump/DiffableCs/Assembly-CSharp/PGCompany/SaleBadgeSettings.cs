namespace PGCompany;

[CreateAssetMenu(fileName = "SaleBadgeGrade", menuName = "Rilisoft/SO/Sale Badge Grade")]
public class SaleBadgeSettings : ScriptableObject
{
	[Header("Range")]
	public int minPercent; //Field offset: 0x18
	[Header("Visual")]
	public Texture bgTexture; //Field offset: 0x20
	public Color bgColor; //Field offset: 0x28
	[Header("Effects")]
	public bool showRays; //Field offset: 0x38
	public bool showFx; //Field offset: 0x39

	public SaleBadgeSettings() { }

}
