using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for AI → EPS.</summary>
public sealed class AiToEpsLogic : ConversionPairLogicBase
{
    public override string From => "ai";
    public override string To => "eps";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "AI to EPS";
}
