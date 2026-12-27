using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for IMG → Minecraft world template.</summary>
public sealed class ImgToMctemplateLogic : ConversionPairLogicBase
{
    public override string From => "img";
    public override string To => "mctemplate";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "IMG to Minecraft world template";
}
