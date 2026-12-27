using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for EGG → XZ.</summary>
public sealed class EggToXzLogic : ConversionPairLogicBase
{
    public override string From => "egg";
    public override string To => "xz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "EGG to XZ";
}
