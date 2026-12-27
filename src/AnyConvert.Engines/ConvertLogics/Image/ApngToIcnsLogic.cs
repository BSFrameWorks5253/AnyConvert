using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for APNG → ICNS.</summary>
public sealed class ApngToIcnsLogic : ConversionPairLogicBase
{
    public override string From => "apng";
    public override string To => "icns";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "APNG to ICNS";
}
