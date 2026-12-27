using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for IMG → TAR.XZ.</summary>
public sealed class ImgToTxzLogic : ConversionPairLogicBase
{
    public override string From => "img";
    public override string To => "txz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "IMG to TAR.XZ";
}
