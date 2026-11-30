namespace MoonSharp.Interpreter.Tree.Expressions;

internal class BinaryOperatorExpression : Expression
{
	private class LinkedList
	{
		public Node Nodes; //Field offset: 0x10
		public Node Last; //Field offset: 0x18
		public Operator OperatorMask; //Field offset: 0x20

		public LinkedList() { }

	}

	private class Node
	{
		public Expression Expr; //Field offset: 0x10
		public Operator Op; //Field offset: 0x18
		public Node Prev; //Field offset: 0x20
		public Node Next; //Field offset: 0x28

		public Node() { }

	}

	[Flags]
	private enum Operator : int
	{
		NotAnOperator = 0,
		Or = 1,
		And = 2,
		Less = 4,
		Greater = 8,
		LessOrEqual = 16,
		GreaterOrEqual = 32,
		NotEqual = 64,
		Equal = 128,
		StrConcat = 256,
		Add = 512,
		Sub = 1024,
		Mul = 4096,
		Div = 8192,
		Mod = 16384,
		Power = 32768,
	}

	private const Operator POWER; //Field offset: 0x0
	private const Operator MUL_DIV_MOD; //Field offset: 0x0
	private const Operator ADD_SUB; //Field offset: 0x0
	private const Operator STRCAT; //Field offset: 0x0
	private const Operator COMPARES; //Field offset: 0x0
	private const Operator LOGIC_AND; //Field offset: 0x0
	private const Operator LOGIC_OR; //Field offset: 0x0
	private Expression m_Exp1; //Field offset: 0x20
	private Expression m_Exp2; //Field offset: 0x28
	private Operator m_Operator; //Field offset: 0x30

	private BinaryOperatorExpression(Expression exp1, Expression exp2, Operator op, ScriptLoadingContext lcontext) { }

	public static void AddExpressionToChain(object chain, Expression exp) { }

	private static void AddNode(LinkedList list, Node node) { }

	public static void AddOperatorToChain(object chain, Token op) { }

	public static object BeginOperatorChain() { }

	public static Expression CommitOperatorChain(object chain, ScriptLoadingContext lcontext) { }

	public virtual void Compile(ByteCode bc) { }

	public static Expression CreatePowerExpression(Expression op1, Expression op2, ScriptLoadingContext lcontext) { }

	private static Expression CreateSubTree(LinkedList list, ScriptLoadingContext lcontext) { }

	public virtual DynValue Eval(ScriptExecutionContext context) { }

	private double EvalArithmetic(DynValue v1, DynValue v2) { }

	private bool EvalComparison(DynValue l, DynValue r, Operator op) { }

	private static OpCode OperatorToOpCode(Operator op) { }

	private static Operator ParseBinaryOperator(Token token) { }

	private static Node PrioritizeLeftAssociative(Node nodes, ScriptLoadingContext lcontext, Operator operatorsToFind) { }

	private static Node PrioritizeRightAssociative(Node nodes, ScriptLoadingContext lcontext, Operator operatorsToFind) { }

	private static bool ShouldInvertBoolean(Operator op) { }

}
