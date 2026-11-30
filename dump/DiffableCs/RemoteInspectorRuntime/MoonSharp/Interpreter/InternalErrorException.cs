namespace MoonSharp.Interpreter;

internal class InternalErrorException : InterpreterException
{

	internal InternalErrorException(string message) { }

	internal InternalErrorException(string format, Object[] args) { }

}
