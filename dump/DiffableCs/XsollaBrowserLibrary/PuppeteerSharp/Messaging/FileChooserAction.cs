namespace PuppeteerSharp.Messaging;

[JsonConverter(typeof(StringEnumConverter))]
internal enum FileChooserAction : int
{
	Accept = 0,
	Fallback = 1,
	Cancel = 2,
}
