using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Photo CD → ICNS.</summary>
public sealed class PcdToIcnsLogic : ConversionPairLogicBase
{
    public override string From => "pcd";
    public override string To => "icns";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Photo CD to ICNS";
}
