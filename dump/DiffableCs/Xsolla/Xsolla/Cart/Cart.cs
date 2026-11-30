namespace Xsolla.Cart;

public class Cart
{
	public string cart_id; //Field offset: 0x10
	public bool is_free; //Field offset: 0x18
	public Price price; //Field offset: 0x20
	public CartItem[] items; //Field offset: 0x28

	public Cart() { }

}
