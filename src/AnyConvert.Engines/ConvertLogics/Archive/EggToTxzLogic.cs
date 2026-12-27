using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for EGG → TAR.XZ.</summary>
public sealed class EggToTxzLogic : ConversionPairLogicBase
{
    public override string From => "egg";
    public override string To => "txz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "EGG to TAR.XZ";
}
