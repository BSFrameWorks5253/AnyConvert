using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for JPG → ICNS.</summary>
public sealed class JpgToIcnsLogic : ConversionPairLogicBase
{
    public override string From => "jpg";
    public override string To => "icns";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "JPG to ICNS";
}
