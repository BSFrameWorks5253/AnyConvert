using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for ICO → ICNS.</summary>
public sealed class IcoToIcnsLogic : ConversionPairLogicBase
{
    public override string From => "ico";
    public override string To => "icns";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "ICO to ICNS";
}
