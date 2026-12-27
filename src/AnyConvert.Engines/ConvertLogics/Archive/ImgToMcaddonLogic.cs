using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for IMG → Minecraft add-on.</summary>
public sealed class ImgToMcaddonLogic : ConversionPairLogicBase
{
    public override string From => "img";
    public override string To => "mcaddon";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "IMG to Minecraft add-on";
}
