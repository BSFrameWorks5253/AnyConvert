using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for ICNS → JPEG 2000.</summary>
public sealed class IcnsToJp2Logic : ConversionPairLogicBase
{
    public override string From => "icns";
    public override string To => "jp2";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "ICNS to JPEG 2000";
}
