//Type is in global namespace

[AddComponentMenu("NGUI/Interaction/Play Sound")]
public class UIPlaySound : MonoBehaviour
{
	internal enum 业世丒丑丄丄丑丁丘 : int
	{
		OnClick = 0,
		OnMouseOver = 1,
		OnMouseOut = 2,
		OnPress = 3,
		OnRelease = 4,
		Custom = 5,
		OnEnable = 6,
		OnDisable = 7,
	}

	public AudioClip audioClip; //Field offset: 0x20
	public 业世丒丑丄丄丑丁丘 trigger; //Field offset: 0x28
	[Range(0, 1)]
	public float volume; //Field offset: 0x2C
	[Range(0, 2)]
	public float pitch; //Field offset: 0x30
	private bool 丒丛丅丌丗专丌与且; //Field offset: 0x34

	protected bool 专上丅丏丏丗丗丝三
	{
		 get { } //Length: 173
	}

	public UIPlaySound() { }

	private void OnClick() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void OnHover(bool 三丛与业业三丛丒三) { }

	private void OnPress(bool 丅丅丏丟七丐下丘丘) { }

	private void OnSelect(bool 丄且丝丘丑丏丝丈丅) { }

	public void Play() { }

	protected bool 丏专世与丕丞专万丆() { }

}
