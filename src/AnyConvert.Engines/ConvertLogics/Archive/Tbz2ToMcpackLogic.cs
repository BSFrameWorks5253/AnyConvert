using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for TAR.BZ2 → Minecraft pack.</summary>
public sealed class Tbz2ToMcpackLogic : ConversionPairLogicBase
{
    public override string From => "tbz2";
    public override string To => "mcpack";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "TAR.BZ2 to Minecraft pack";
}
