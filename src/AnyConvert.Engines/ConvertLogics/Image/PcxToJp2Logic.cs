using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PCX → JPEG 2000.</summary>
public sealed class PcxToJp2Logic : ConversionPairLogicBase
{
    public override string From => "pcx";
    public override string To => "jp2";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PCX to JPEG 2000";
}
