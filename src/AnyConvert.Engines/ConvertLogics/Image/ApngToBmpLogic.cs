using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for APNG → BMP.</summary>
public sealed class ApngToBmpLogic : ConversionPairLogicBase
{
    public override string From => "apng";
    public override string To => "bmp";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "APNG to BMP";
}
