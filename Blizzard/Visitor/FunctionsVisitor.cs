using Antlr4.Runtime.Misc;
using System;
using System.Linq;

namespace Blizzard.Visitor;

public partial class BlizzardVisitor
{
	/// <summary>
	/// Override visitor for void function definitions. Adds the function to <see cref="Functions"/>.
	/// </summary>
	/// <param name="context">The function definition parser context</param>
	/// <returns>The <see cref="Function"/> representation of the function definition</returns>
	public override object VisitVoidFunctionDefinition([NotNull] blizzardParser.VoidFunctionDefinitionContext context)
	{
		var name = context.IDENTIFIER().GetText();
		var body = context.statement();
		var retVal = context.return_void_statement()?.functionCall();
		var args = context.parameter_declaration()
			.Select(p => new Function.Parameter(p.type().GetText(), p.IDENTIFIER().GetText()))
			.ToArray();

		var func = new Function(name, "void", args, (@params) =>
		{
			foreach (var statement in body)
			{
				Visit(statement);
			}
			return new object();
		});

		Functions.Add(name, func);

		if (retVal is not null && Functions[retVal.IDENTIFIER().GetText()].ReturnType != "void")
		{
			throw new Exception("Return value does not match return type.");
		}

		return func;
	}

	/// <summary>
	/// Override visitor for function definitions with a return type. Adds the function to <see cref="Functions"/>.
	/// </summary>
	/// <param name="context">The function definition parser context</param>
	/// <returns>The <see cref="Function"/> representation of the function definition</returns>
	public override object VisitTypeFunctionDefinition([NotNull] blizzardParser.TypeFunctionDefinitionContext context)
	{
		var name = context.IDENTIFIER().GetText();
		var body = context.statement();
		var retType = context.type().GetText();
		var args = context.parameter_declaration()
					.Select(p => new Function.Parameter(p.type().GetText(), p.IDENTIFIER().GetText()))
					.ToArray();

		var func = new Function(name, retType, args, (@params) =>
		{
			foreach (var statement in body)
			{
				Visit(statement);
			}

			if (context.return_statement().literal() is { } l)
			{
				if (l.STRING() is { } s)
				{
					if (retType != "str")
					{
						throw new Exception("Return value does not match return type.");
					}

					return s.GetText();
				}
				else if (l.INTEGER() is { } i)
				{
					if (retType != "int")
					{
						throw new Exception("Return value does not match return type.");
					}

					return i.GetText();
				}
				else if (l.DECIMAL() is { } d)
				{
					if (retType != "dec")
					{
						throw new Exception("Return value does not match return type.");
					}

					return d.GetText();
				}
				else
				{
					throw new NotImplementedException("Returning value is not valid.");
				}
			}
			else if (context.return_statement().IDENTIFIER() is { } id)
			{
				if (!Variables.ContainsKey(id.GetText()))
				{
					throw new Exception($"Unknown identifier `{id.GetText()}`");
				}

				var variable = Variables[id.GetText()];
				if (variable.Type != retType)
				{
					throw new Exception("Return value does not match return type.");
				}

				return variable.Value;
			}
			else if (context.return_statement().expression() is { } expr)
			{
				return Visit(expr);
			}
			else
			{
				throw new NotImplementedException("Return value is not valid.");
			}
		});

		Functions.Add(name, func);
		return func;
	}

	/// <summary>
	/// Override visitor for function calls
	/// </summary>
	/// <param name="context">The function call parser context</param>
	/// <returns>The result of computing the called function</returns>
	public override object VisitFunctionCall([NotNull] blizzardParser.FunctionCallContext context)
	{
		var func_name = context.IDENTIFIER().GetText();
		var @params = context.expression().Select(e => Visit(e)).ToArray();

		var func = Functions[func_name];

		var required_args = func.Parameters;
		if (required_args is not null && required_args.Length != 0)
		{
			if (required_args.Length != @params.Length)
			{
				throw new Exception($"Invalid call signature for method `{func_name}`");
			}

			foreach (var ((type, name), passed) in required_args.Zip(@params))
			{
				Variables.Add(name, new Variable(name, type, passed));
			}
		}

		// TODO: Fix WRITE and WRITELN to not have null Parameters.
		// TODO: Don't pass params if there are no required args.
		var res = func.Exec(@params);
		if (required_args is not null)
		{
			foreach (var (_, name) in required_args)
			{
				Variables.Remove(name);
			}
		}
		return res;
	}
}
