using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for TAR.ZST → Minecraft pack.</summary>
public sealed class TzstToMcpackLogic : ConversionPairLogicBase
{
    public override string From => "tzst";
    public override string To => "mcpack";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "TAR.ZST to Minecraft pack";
}
