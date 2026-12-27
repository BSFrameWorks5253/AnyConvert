using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for MNG → BMP.</summary>
public sealed class MngToBmpLogic : ConversionPairLogicBase
{
    public override string From => "mng";
    public override string To => "bmp";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "MNG to BMP";
}
