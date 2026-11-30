//Type is in global namespace

public class BtnBannerSmile : ButtonBannerBase
{
	public string tagForClick; //Field offset: 0x28

	public BtnBannerSmile() { }

	public virtual bool BannerIsActive() { }

	public virtual void OnChangeLocalize() { }

	public virtual void OnClickButton() { }

	public virtual void OnHide() { }

	public virtual void OnShow() { }

}
