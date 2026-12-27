using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for IMG → TAR.</summary>
public sealed class ImgToTarLogic : ConversionPairLogicBase
{
    public override string From => "img";
    public override string To => "tar";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "IMG to TAR";
}
