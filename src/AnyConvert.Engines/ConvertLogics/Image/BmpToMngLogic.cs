using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for BMP → MNG.</summary>
public sealed class BmpToMngLogic : ConversionPairLogicBase
{
    public override string From => "bmp";
    public override string To => "mng";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "BMP to MNG";
}
