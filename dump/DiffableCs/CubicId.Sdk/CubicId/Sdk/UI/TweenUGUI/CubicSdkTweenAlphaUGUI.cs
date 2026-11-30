namespace CubicId.Sdk.UI.TweenUGUI;

internal sealed class CubicSdkTweenAlphaUGUI : CubicSdkTween
{
	public Image _target; //Field offset: 0x58
	public float fromAlpha; //Field offset: 0x60
	public float toAlpha; //Field offset: 0x64
	[HideInInspector]
	public float initial; //Field offset: 0x68

	public Image Target
	{
		 get { } //Length: 141
	}

	public CubicSdkTweenAlphaUGUI() { }

	public Image get_Target() { }

	public virtual void GetInitial() { }

	protected virtual void OnUpdate(float value) { }

	internal void PlayCustom(float from, float to) { }

	internal void PlayCustom(float from, float to, float duration, AnimationCurve animationCurve = null) { }

	private void SetAlpha(Image image, float alpha) { }

	public virtual void SetInitial() { }

}
