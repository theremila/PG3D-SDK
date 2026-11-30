//Type is in global namespace

public class MaterialToChange
{
	public string description; //Field offset: 0x10
	public Color[] cicleColors; //Field offset: 0x18
	public Material[] materials; //Field offset: 0x20
	public Single[] cicleLerp; //Field offset: 0x28
	public bool changecolor; //Field offset: 0x30
	[HideInInspector]
	public Color currentColor; //Field offset: 0x34
	[HideInInspector]
	public float currentLerp; //Field offset: 0x44

	public MaterialToChange() { }

}
