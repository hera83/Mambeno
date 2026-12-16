using System.ComponentModel;
using System.Text.Json.Serialization;

namespace api.Dtos.Recipes;

/// <summary>Sværhedsgrad som i Mors Opskrifter. Mambeno angiver ikke sværhedsgrad, så den er altid null her.</summary>
[Description("Difficulty as in Mors Opskrifter: Let (easy), Middel (medium) or Svær (hard). Mambeno doesn't specify a difficulty.")]
[JsonConverter(typeof(JsonStringEnumConverter<Difficulty>))]
public enum Difficulty
{
    Let,
    Middel,
    Svær
}
