namespace Blizzard;

/// <summary>
/// A Blizzard variable
/// </summary>
/// <param name="Name">The name of the variable</param>
/// <param name="Type">The type of the variable</param>
/// <param name="Value">The value of the variable</param>
internal record Variable(string Name, string Type, object Value);
