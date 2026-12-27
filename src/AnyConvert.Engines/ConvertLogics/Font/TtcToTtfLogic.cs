using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Font;

/// <summary>Conversion logic script for TTC → TTF.</summary>
public sealed class TtcToTtfLogic : ConversionPairLogicBase
{
    public override string From => "ttc";
    public override string To => "ttf";
    public override FormatCategory Category => FormatCategory.Font;
    public override string DisplayName => "TTC to TTF";
}
