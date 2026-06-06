using Antlr4.Runtime.Misc;
using System;

namespace Blizzard.Visitor;

public partial class BlizzardVisitor
{
	/// <summary>
	/// Override visitor for parentheses expressions
	/// </summary>
	/// <param name="context">The parentheses expression parser context</param>
	/// <returns>The result of visiting the expression wrapped in parentheses</returns>
	public override object VisitParenthesesExpression([NotNull] blizzardParser.ParenthesesExpressionContext context)
	{
		return Visit(context.expression());
	}

	/// <summary>
	/// Override visitor for multiplication or division expressions
	/// </summary>
	/// <param name="context">The multiplication or division expression parser context</param>
	/// <returns>The computed multiplication or division result</returns>
	/// <exception cref="NotImplementedException">Thrown when the operation cannot be performed on the types</exception>
	public override object VisitMulDivExpression([NotNull] blizzardParser.MulDivExpressionContext context)
	{
		var LHS = Visit(context.expression()[0]);
		var RHS = Visit(context.expression()[1]);
		var op = context.MUL_DIV().GetText();

		if (LHS is string || RHS is string)
			throw new NotImplementedException($"Operation `{op}` doesn't exist on type `str`");

		else if (LHS is double || RHS is double)
		{
			var ld = double.Parse($"{LHS}");
			var rd = double.Parse($"{RHS}");

			return op == "*" ? ld * rd : ld / rd;
		}

		else if (LHS is int || RHS is int)
		{
			var li = int.Parse($"{LHS}");
			var ri = int.Parse($"{RHS}");

			return op == "*" ? li * ri : li / ri;
		}

		throw new NotImplementedException($"Cannot determine types for operation `{op}`");
	}

	/// <summary>
	/// Override visitor for addition or subtraction expressions
	/// </summary>
	/// <param name="context">The addition or subtraction expression parser context</param>
	/// <returns></returns>
	/// <exception cref="NotImplementedException">Thrown when the operation cannot be performed on the types</exception>
	public override object VisitAddSubExpression([NotNull] blizzardParser.AddSubExpressionContext context)
	{
		var LHS = Visit(context.expression()[0]);
		var RHS = Visit(context.expression()[1]);
		var op = context.ADD_SUB().GetText();

		if (LHS is string || RHS is string)
		{
			return op == "+"
				? $"{LHS}{RHS}"
				: throw new NotImplementedException("Operation `-` doesn't exist on type `str`");
		}

		else if (LHS is double || RHS is double)
		{
			var ld = double.Parse($"{LHS}");
			var rd = double.Parse($"{RHS}");

			return op == "+" ? ld + rd : ld - rd;
		}

		else if (LHS is int || RHS is int)
		{
			var li = int.Parse($"{LHS}");
			var ri = int.Parse($"{RHS}");

			return op == "+" ? li + ri : li - ri;
		}

		throw new NotImplementedException($"Cannot determine types for operation `{op}`");
	}

	/// <summary>
	/// Override visitor for identifier expressions
	/// </summary>
	/// <param name="context">The identifier expression context</param>
	/// <returns>The value of the variable associated with <paramref name="context"/></returns>
	/// <exception cref="DirectoryNotFoundException">Thrown when the identifier is not defined</exception>
	public override object VisitIdentifierExpression([NotNull] blizzardParser.IdentifierExpressionContext context)
	{
		return Variables.ContainsKey(context.IDENTIFIER().GetText())
			? Variables[context.IDENTIFIER().GetText()].Value
			: throw new Exception($"Unknown identifier `{context.IDENTIFIER().GetText()}`");
	}
}

