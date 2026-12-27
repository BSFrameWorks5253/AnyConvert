using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for AI → WMF.</summary>
public sealed class AiToWmfLogic : ConversionPairLogicBase
{
    public override string From => "ai";
    public override string To => "wmf";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "AI to WMF";
}
