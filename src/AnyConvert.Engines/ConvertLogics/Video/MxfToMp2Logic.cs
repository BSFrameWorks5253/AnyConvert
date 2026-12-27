using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MXF → MP2.</summary>
public sealed class MxfToMp2Logic : ConversionPairLogicBase
{
    public override string From => "mxf";
    public override string To => "mp2";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MXF to MP2";
}
