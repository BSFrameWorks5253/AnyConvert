using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for IMG → Minecraft world.</summary>
public sealed class ImgToMcworldLogic : ConversionPairLogicBase
{
    public override string From => "img";
    public override string To => "mcworld";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "IMG to Minecraft world";
}
