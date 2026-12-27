using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for EGG → TAR.</summary>
public sealed class EggToTarLogic : ConversionPairLogicBase
{
    public override string From => "egg";
    public override string To => "tar";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "EGG to TAR";
}
