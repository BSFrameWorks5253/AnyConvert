using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for AVI → DV.</summary>
public sealed class AviToDvLogic : ConversionPairLogicBase
{
    public override string From => "avi";
    public override string To => "dv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "AVI to DV";
}
