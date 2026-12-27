using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for 3GP → MXF.</summary>
public sealed class ThreegpToMxfLogic : ConversionPairLogicBase
{
    public override string From => "3gp";
    public override string To => "mxf";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "3GP to MXF";
}
