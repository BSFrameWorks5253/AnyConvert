using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for LHA → Minecraft pack.</summary>
public sealed class LhaToMcpackLogic : ConversionPairLogicBase
{
    public override string From => "lha";
    public override string To => "mcpack";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "LHA to Minecraft pack";
}
