using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for IMG → Modrinth modpack.</summary>
public sealed class ImgToMrpackLogic : ConversionPairLogicBase
{
    public override string From => "img";
    public override string To => "mrpack";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "IMG to Modrinth modpack";
}
