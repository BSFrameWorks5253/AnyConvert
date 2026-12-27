using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Font;

/// <summary>Conversion logic script for TTF → WOFF2.</summary>
public sealed class TtfToWoff2Logic : ConversionPairLogicBase
{
    public override string From => "ttf";
    public override string To => "woff2";
    public override FormatCategory Category => FormatCategory.Font;
    public override string DisplayName => "TTF to WOFF2";
}
