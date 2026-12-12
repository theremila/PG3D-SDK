//Type is in global namespace

[AddComponentMenu("NGUI/Interaction/Play Sound")]
public class UIPlaySound : MonoBehaviour
{
	internal enum 丒七丕丛不丄三下丌 : int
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
	public 丒七丕丛不丄三下丌 trigger; //Field offset: 0x28
	[Range(0, 1)]
	public float volume; //Field offset: 0x2C
	[Range(0, 2)]
	public float pitch; //Field offset: 0x30
	private bool 丂丅丌丆丘丐三丏丈; //Field offset: 0x34

	protected bool 丞业丟丈丒丝专丟丗
	{
		 get { } //Length: 173
	}

	public UIPlaySound() { }

	private void OnClick() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void OnHover(bool 业世丐东丐丗丞万丌) { }

	private void OnPress(bool 丁丟丗丏丑丙七丑不) { }

	private void OnSelect(bool 丅丌丌丈万业丆且七) { }

	public void Play() { }

	protected bool 下不丝一丏丟东丛业() { }

}
