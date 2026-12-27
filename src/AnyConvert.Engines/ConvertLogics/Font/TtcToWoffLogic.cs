using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Font;

/// <summary>Conversion logic script for TTC → WOFF.</summary>
public sealed class TtcToWoffLogic : ConversionPairLogicBase
{
    public override string From => "ttc";
    public override string To => "woff";
    public override FormatCategory Category => FormatCategory.Font;
    public override string DisplayName => "TTC to WOFF";
}
