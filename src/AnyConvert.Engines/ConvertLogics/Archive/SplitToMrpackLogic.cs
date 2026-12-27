using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for Split Archive → Modrinth modpack.</summary>
public sealed class SplitToMrpackLogic : ConversionPairLogicBase
{
    public override string From => "split";
    public override string To => "mrpack";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "Split Archive to Modrinth modpack";
}
