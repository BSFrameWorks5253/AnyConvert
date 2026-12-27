using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for NUT → MXF.</summary>
public sealed class NutToMxfLogic : ConversionPairLogicBase
{
    public override string From => "nut";
    public override string To => "mxf";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "NUT to MXF";
}
