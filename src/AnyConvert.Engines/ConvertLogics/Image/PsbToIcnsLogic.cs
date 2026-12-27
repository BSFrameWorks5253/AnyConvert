using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PSB → ICNS.</summary>
public sealed class PsbToIcnsLogic : ConversionPairLogicBase
{
    public override string From => "psb";
    public override string To => "icns";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PSB to ICNS";
}
