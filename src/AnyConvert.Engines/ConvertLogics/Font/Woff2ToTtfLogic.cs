using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Font;

/// <summary>Conversion logic script for WOFF2 → TTF.</summary>
public sealed class Woff2ToTtfLogic : ConversionPairLogicBase
{
    public override string From => "woff2";
    public override string To => "ttf";
    public override FormatCategory Category => FormatCategory.Font;
    public override string DisplayName => "WOFF2 to TTF";
}
