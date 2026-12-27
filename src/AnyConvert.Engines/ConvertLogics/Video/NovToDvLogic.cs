using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for NOV → DV.</summary>
public sealed class NovToDvLogic : ConversionPairLogicBase
{
    public override string From => "nov";
    public override string To => "dv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "NOV to DV";
}
