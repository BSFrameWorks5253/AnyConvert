using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for EGG → TAR.GZ.</summary>
public sealed class EggToTgzLogic : ConversionPairLogicBase
{
    public override string From => "egg";
    public override string To => "tgz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "EGG to TAR.GZ";
}
