namespace System.IO.Compression;

internal enum MatchState : int
{
	HasSymbol = 1,
	HasMatch = 2,
	HasSymbolAndMatch = 3,
}
