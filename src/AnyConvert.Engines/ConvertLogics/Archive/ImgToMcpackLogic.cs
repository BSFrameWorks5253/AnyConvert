using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for IMG → Minecraft pack.</summary>
public sealed class ImgToMcpackLogic : ConversionPairLogicBase
{
    public override string From => "img";
    public override string To => "mcpack";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "IMG to Minecraft pack";
}
