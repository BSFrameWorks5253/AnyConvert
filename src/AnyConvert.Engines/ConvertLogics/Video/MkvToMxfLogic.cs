using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MKV → MXF.</summary>
public sealed class MkvToMxfLogic : ConversionPairLogicBase
{
    public override string From => "mkv";
    public override string To => "mxf";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MKV to MXF";
}
