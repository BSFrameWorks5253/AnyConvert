using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MXF → MKV.</summary>
public sealed class MxfToMkvLogic : ConversionPairLogicBase
{
    public override string From => "mxf";
    public override string To => "mkv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MXF to MKV";
}
