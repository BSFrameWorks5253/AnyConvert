using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for MIFF → BMP.</summary>
public sealed class MiffToBmpLogic : ConversionPairLogicBase
{
    public override string From => "miff";
    public override string To => "bmp";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "MIFF to BMP";
}
