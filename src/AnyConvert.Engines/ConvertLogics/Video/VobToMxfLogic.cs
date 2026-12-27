using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for VOB → MXF.</summary>
public sealed class VobToMxfLogic : ConversionPairLogicBase
{
    public override string From => "vob";
    public override string To => "mxf";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "VOB to MXF";
}
