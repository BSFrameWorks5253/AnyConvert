using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for JPEG 2000 → ICNS.</summary>
public sealed class Jp2ToIcnsLogic : ConversionPairLogicBase
{
    public override string From => "jp2";
    public override string To => "icns";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "JPEG 2000 to ICNS";
}
