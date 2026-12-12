//Type is in global namespace

internal sealed class ButtonPressEffect : PGBehaviour
{
	[SerializeField]
	private List<ButtonPressEffectMover> moveOnPress; //Field offset: 0x50
	[SerializeField]
	private ButtonPressEffectAnimationPlayer animationPlayer; //Field offset: 0x58
	[SerializeField]
	private ButtonPressEffectAudioPlayer audioPlayer; //Field offset: 0x60
	[SerializeField]
	private List<GameObject> enableOnPress; //Field offset: 0x68
	[SerializeField]
	private List<GameObject> enableOnRelease; //Field offset: 0x70

	public ButtonPressEffect() { }

	private void OnPress(bool 上丝上丏丟丑万丘丂) { }

}
