using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Font;

/// <summary>Conversion logic script for WOFF → TTF.</summary>
public sealed class WoffToTtfLogic : ConversionPairLogicBase
{
    public override string From => "woff";
    public override string To => "ttf";
    public override FormatCategory Category => FormatCategory.Font;
    public override string DisplayName => "WOFF to TTF";
}
