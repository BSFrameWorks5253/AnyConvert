using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for DV → WMA.</summary>
public sealed class DvToWmaLogic : ConversionPairLogicBase
{
    public override string From => "dv";
    public override string To => "wma";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "DV to WMA";
}
