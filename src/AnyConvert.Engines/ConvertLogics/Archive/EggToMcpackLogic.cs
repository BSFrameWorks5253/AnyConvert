using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for EGG → Minecraft pack.</summary>
public sealed class EggToMcpackLogic : ConversionPairLogicBase
{
    public override string From => "egg";
    public override string To => "mcpack";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "EGG to Minecraft pack";
}
