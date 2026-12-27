using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Font;

/// <summary>Conversion logic script for TTF → WOFF.</summary>
public sealed class TtfToWoffLogic : ConversionPairLogicBase
{
    public override string From => "ttf";
    public override string To => "woff";
    public override FormatCategory Category => FormatCategory.Font;
    public override string DisplayName => "TTF to WOFF";
}
