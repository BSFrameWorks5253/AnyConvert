using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MXF → OGG.</summary>
public sealed class MxfToOggLogic : ConversionPairLogicBase
{
    public override string From => "mxf";
    public override string To => "ogg";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MXF to OGG";
}
