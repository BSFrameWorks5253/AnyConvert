using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for IMG → TAR.GZ.</summary>
public sealed class ImgToTgzLogic : ConversionPairLogicBase
{
    public override string From => "img";
    public override string To => "tgz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "IMG to TAR.GZ";
}
