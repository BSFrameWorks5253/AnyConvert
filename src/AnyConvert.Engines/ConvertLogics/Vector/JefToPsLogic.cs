using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for JEF → PS.</summary>
public sealed class JefToPsLogic : ConversionPairLogicBase
{
    public override string From => "jef";
    public override string To => "ps";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "JEF to PS";
}
