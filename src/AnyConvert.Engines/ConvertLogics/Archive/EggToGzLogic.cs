using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for EGG → GZ.</summary>
public sealed class EggToGzLogic : ConversionPairLogicBase
{
    public override string From => "egg";
    public override string To => "gz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "EGG to GZ";
}
