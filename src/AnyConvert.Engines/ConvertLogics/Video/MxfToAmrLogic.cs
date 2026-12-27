using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MXF → AMR.</summary>
public sealed class MxfToAmrLogic : ConversionPairLogicBase
{
    public override string From => "mxf";
    public override string To => "amr";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MXF to AMR";
}
