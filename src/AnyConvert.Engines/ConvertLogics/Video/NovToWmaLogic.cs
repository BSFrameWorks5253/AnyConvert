using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for NOV → WMA.</summary>
public sealed class NovToWmaLogic : ConversionPairLogicBase
{
    public override string From => "nov";
    public override string To => "wma";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "NOV to WMA";
}
