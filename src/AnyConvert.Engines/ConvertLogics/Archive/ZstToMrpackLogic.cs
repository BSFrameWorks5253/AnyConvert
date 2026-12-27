using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for ZST → Modrinth modpack.</summary>
public sealed class ZstToMrpackLogic : ConversionPairLogicBase
{
    public override string From => "zst";
    public override string To => "mrpack";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "ZST to Modrinth modpack";
}
