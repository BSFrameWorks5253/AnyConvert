using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Photo CD → BMP.</summary>
public sealed class PcdToBmpLogic : ConversionPairLogicBase
{
    public override string From => "pcd";
    public override string To => "bmp";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Photo CD to BMP";
}
