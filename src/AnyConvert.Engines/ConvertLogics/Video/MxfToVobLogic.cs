using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MXF → VOB.</summary>
public sealed class MxfToVobLogic : ConversionPairLogicBase
{
    public override string From => "mxf";
    public override string To => "vob";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MXF to VOB";
}
