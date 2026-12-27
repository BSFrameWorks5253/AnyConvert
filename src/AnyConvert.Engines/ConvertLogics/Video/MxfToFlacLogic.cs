using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MXF → FLAC.</summary>
public sealed class MxfToFlacLogic : ConversionPairLogicBase
{
    public override string From => "mxf";
    public override string To => "flac";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MXF to FLAC";
}
