using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Font;

/// <summary>Conversion logic script for TTC → WOFF2.</summary>
public sealed class TtcToWoff2Logic : ConversionPairLogicBase
{
    public override string From => "ttc";
    public override string To => "woff2";
    public override FormatCategory Category => FormatCategory.Font;
    public override string DisplayName => "TTC to WOFF2";
}
