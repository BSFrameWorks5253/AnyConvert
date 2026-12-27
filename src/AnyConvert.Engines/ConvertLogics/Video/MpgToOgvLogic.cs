using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MPEG → OGV.</summary>
public sealed class MpgToOgvLogic : ConversionPairLogicBase
{
    public override string From => "mpg";
    public override string To => "ogv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MPEG to OGV";
}
