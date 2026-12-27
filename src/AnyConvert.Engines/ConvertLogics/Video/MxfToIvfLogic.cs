using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MXF → IVF.</summary>
public sealed class MxfToIvfLogic : ConversionPairLogicBase
{
    public override string From => "mxf";
    public override string To => "ivf";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MXF to IVF";
}
