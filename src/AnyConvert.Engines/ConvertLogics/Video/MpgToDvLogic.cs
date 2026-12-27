using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MPEG → DV.</summary>
public sealed class MpgToDvLogic : ConversionPairLogicBase
{
    public override string From => "mpg";
    public override string To => "dv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MPEG to DV";
}
