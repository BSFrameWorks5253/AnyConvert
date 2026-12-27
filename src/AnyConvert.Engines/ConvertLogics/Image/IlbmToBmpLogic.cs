using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for IFF ILBM (Deluxe Paint) → BMP.</summary>
public sealed class IlbmToBmpLogic : ConversionPairLogicBase
{
    public override string From => "ilbm";
    public override string To => "bmp";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "IFF ILBM (Deluxe Paint) to BMP";
}
