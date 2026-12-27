using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for MNG → ICNS.</summary>
public sealed class MngToIcnsLogic : ConversionPairLogicBase
{
    public override string From => "mng";
    public override string To => "icns";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "MNG to ICNS";
}
