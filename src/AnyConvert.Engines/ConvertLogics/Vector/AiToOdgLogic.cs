using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for AI → ODG.</summary>
public sealed class AiToOdgLogic : ConversionPairLogicBase
{
    public override string From => "ai";
    public override string To => "odg";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "AI to ODG";
}
