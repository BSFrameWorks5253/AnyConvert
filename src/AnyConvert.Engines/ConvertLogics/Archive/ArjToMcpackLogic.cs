using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for ARJ → Minecraft pack.</summary>
public sealed class ArjToMcpackLogic : ConversionPairLogicBase
{
    public override string From => "arj";
    public override string To => "mcpack";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "ARJ to Minecraft pack";
}
