//Type is in global namespace

public class BtnBannerNewGun : ButtonBannerBase
{
	public UILabel lbPrice; //Field offset: 0x28
	public UILabel lbSale; //Field offset: 0x30
	public UISprite sprCoinImg; //Field offset: 0x38
	public string tagForClick; //Field offset: 0x40
	public UITexture txGun; //Field offset: 0x48

	public BtnBannerNewGun() { }

	public virtual bool BannerIsActive() { }

	public virtual void OnChangeLocalize() { }

	public virtual void OnClickButton() { }

	public virtual void OnHide() { }

	public virtual void OnShow() { }

	public virtual void OnUpdateParameter() { }

}
