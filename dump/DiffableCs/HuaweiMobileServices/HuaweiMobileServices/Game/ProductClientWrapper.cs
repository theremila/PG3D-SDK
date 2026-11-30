namespace HuaweiMobileServices.Game;

public class ProductClientWrapper : JavaObjectWrapper, IProductClient
{

	public ProductClientWrapper(AndroidJavaObject javaObject) { }

	public override ITask<IList`1<ProductOrderInfo>> GetMissProductOrder() { }

}
