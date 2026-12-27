using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for HEIC → ICNS.</summary>
public sealed class HeicToIcnsLogic : ConversionPairLogicBase
{
    public override string From => "heic";
    public override string To => "icns";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "HEIC to ICNS";
}
