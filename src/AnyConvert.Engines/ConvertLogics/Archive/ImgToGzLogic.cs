using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for IMG → GZ.</summary>
public sealed class ImgToGzLogic : ConversionPairLogicBase
{
    public override string From => "img";
    public override string To => "gz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "IMG to GZ";
}
