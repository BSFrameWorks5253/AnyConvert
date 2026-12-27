using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for EGG → Minecraft world template.</summary>
public sealed class EggToMctemplateLogic : ConversionPairLogicBase
{
    public override string From => "egg";
    public override string To => "mctemplate";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "EGG to Minecraft world template";
}
