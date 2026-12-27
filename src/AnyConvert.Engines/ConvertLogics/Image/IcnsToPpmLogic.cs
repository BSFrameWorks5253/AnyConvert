using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for ICNS → PPM.</summary>
public sealed class IcnsToPpmLogic : ConversionPairLogicBase
{
    public override string From => "icns";
    public override string To => "ppm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "ICNS to PPM";
}
