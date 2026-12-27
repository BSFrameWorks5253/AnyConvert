using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for ICNS → TGA.</summary>
public sealed class IcnsToTgaLogic : ConversionPairLogicBase
{
    public override string From => "icns";
    public override string To => "tga";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "ICNS to TGA";
}
