using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for TAR.ZST → Modrinth modpack.</summary>
public sealed class TzstToMrpackLogic : ConversionPairLogicBase
{
    public override string From => "tzst";
    public override string To => "mrpack";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "TAR.ZST to Modrinth modpack";
}
