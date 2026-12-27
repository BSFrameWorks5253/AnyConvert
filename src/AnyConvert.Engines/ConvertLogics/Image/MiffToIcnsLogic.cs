using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for MIFF → ICNS.</summary>
public sealed class MiffToIcnsLogic : ConversionPairLogicBase
{
    public override string From => "miff";
    public override string To => "icns";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "MIFF to ICNS";
}
