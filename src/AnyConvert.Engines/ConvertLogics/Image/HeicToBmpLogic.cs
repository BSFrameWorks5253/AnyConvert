using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for HEIC → BMP.</summary>
public sealed class HeicToBmpLogic : ConversionPairLogicBase
{
    public override string From => "heic";
    public override string To => "bmp";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "HEIC to BMP";
}
