using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for AI → PS.</summary>
public sealed class AiToPsLogic : ConversionPairLogicBase
{
    public override string From => "ai";
    public override string To => "ps";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "AI to PS";
}
