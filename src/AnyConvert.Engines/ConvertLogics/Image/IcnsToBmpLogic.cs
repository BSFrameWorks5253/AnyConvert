using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for ICNS → BMP.</summary>
public sealed class IcnsToBmpLogic : ConversionPairLogicBase
{
    public override string From => "icns";
    public override string To => "bmp";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "ICNS to BMP";
}
