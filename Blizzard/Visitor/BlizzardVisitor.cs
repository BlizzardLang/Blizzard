using Antlr4.Runtime.Misc;
using System;
using System.Collections.Generic;

namespace Blizzard.Visitor;

/// <summary>
/// Handles the implementation for visiting each node
/// </summary>
public partial class BlizzardVisitor : blizzardBaseVisitor<object>
{
    /// <summary>
    /// Maps the variable names to their variables
    /// </summary>
    internal Dictionary<string, Variable> Variables = new();
    /// <summary>
    /// Maps the default function names to their functions
    /// </summary>
    internal Dictionary<string, Function> Functions = BuiltinFunctions.GetDict();

    /// <summary>
    /// Override visitor for literals
    /// </summary>
    /// <param name="context">The literal parser context</param>
    /// <returns>The literal as the correctly parsed type</returns>
    /// <exception cref="NotImplementedException">Thrown when the variable type of the literal is unrecognized.
    ///     This should never get thrown as literals will not get parsed as other types.</exception>
    public override object VisitLiteral([NotNull] blizzardParser.LiteralContext context)
    {
        if (context.STRING() is { } s)
            return s.GetText()[1..^1]; // Exclude the quotation marks

        if (context.INTEGER() is { } i)
            return int.Parse(i.GetText());

        if (context.DECIMAL() is { } d)
            return double.Parse(d.GetText());

        throw new NotImplementedException("Unexpected variable type encountered.");
    }

    public override object VisitType([NotNull] blizzardParser.TypeContext context)
    {
        if (context.TYPE_NAME() is { } t)
            return t.GetText();

        if (context.IDENTIFIER() is { } i)
            return i.GetText();

        throw new NotImplementedException("Unexpected type name encountered.");
    }

    /// <summary>
    /// Override visitor for variable declarations. Adds the variable to <see cref="Variables"/>.
    /// </summary>
    /// <param name="context">The variable declaration parser context</param>
    /// <returns>The <see cref="Variable"/> representation of the parsed variable</returns>
    public override object VisitVariableDeclaration([NotNull] blizzardParser.VariableDeclarationContext context)
    {
        var type = context.type().GetText();
        var name = context.IDENTIFIER().GetText();
        object value = Visit(context.expression());

        var variable = new Variable(name, type, value);

        // Add the variable to our Dictionary
        Variables.Add(name, variable);
        return variable;
    }
}
