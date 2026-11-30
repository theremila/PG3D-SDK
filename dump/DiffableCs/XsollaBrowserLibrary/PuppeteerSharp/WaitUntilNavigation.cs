namespace PuppeteerSharp;

internal enum WaitUntilNavigation : int
{
	Load = 0,
	DOMContentLoaded = 1,
	Networkidle0 = 2,
	Networkidle2 = 3,
}
