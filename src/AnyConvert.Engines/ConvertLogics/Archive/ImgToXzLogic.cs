using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for IMG → XZ.</summary>
public sealed class ImgToXzLogic : ConversionPairLogicBase
{
    public override string From => "img";
    public override string To => "xz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "IMG to XZ";
}
