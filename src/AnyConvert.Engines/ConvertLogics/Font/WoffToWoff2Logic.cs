using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Font;

/// <summary>Conversion logic script for WOFF → WOFF2.</summary>
public sealed class WoffToWoff2Logic : ConversionPairLogicBase
{
    public override string From => "woff";
    public override string To => "woff2";
    public override FormatCategory Category => FormatCategory.Font;
    public override string DisplayName => "WOFF to WOFF2";
}
