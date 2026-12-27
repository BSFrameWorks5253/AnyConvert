using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for DPX → JPEG 2000.</summary>
public sealed class DpxToJp2Logic : ConversionPairLogicBase
{
    public override string From => "dpx";
    public override string To => "jp2";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "DPX to JPEG 2000";
}
