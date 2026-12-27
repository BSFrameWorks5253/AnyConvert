using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for BIK → MXF.</summary>
public sealed class BikToMxfLogic : ConversionPairLogicBase
{
    public override string From => "bik";
    public override string To => "mxf";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "BIK to MXF";
}
