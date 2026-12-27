using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MXF → NUT.</summary>
public sealed class MxfToNutLogic : ConversionPairLogicBase
{
    public override string From => "mxf";
    public override string To => "nut";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MXF to NUT";
}
