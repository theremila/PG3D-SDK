//Type is in global namespace

internal interface IBrowserMouseInput
{

	public IBrowserCommand Click(decimal x, decimal y, Action<Decimal, Decimal> callback = null) { }

	public IBrowserCommand MoveTo(decimal x, decimal y, Action<Decimal, Decimal> callback = null) { }

}
