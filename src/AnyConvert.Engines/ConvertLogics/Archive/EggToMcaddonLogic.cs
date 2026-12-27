using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for EGG → Minecraft add-on.</summary>
public sealed class EggToMcaddonLogic : ConversionPairLogicBase
{
    public override string From => "egg";
    public override string To => "mcaddon";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "EGG to Minecraft add-on";
}
