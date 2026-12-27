using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MPEG → MXF.</summary>
public sealed class MpgToMxfLogic : ConversionPairLogicBase
{
    public override string From => "mpg";
    public override string To => "mxf";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MPEG to MXF";
}
