using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for NUT → WMA.</summary>
public sealed class NutToWmaLogic : ConversionPairLogicBase
{
    public override string From => "nut";
    public override string To => "wma";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "NUT to WMA";
}
