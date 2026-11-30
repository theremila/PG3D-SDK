namespace PuppeteerSharp.PageCoverage;

internal class Coverage : ICoverage
{
	private readonly JSCoverage _jsCoverage; //Field offset: 0x10
	private readonly CSSCoverage _cssCoverage; //Field offset: 0x18

	internal Coverage(CDPSession client) { }

}
