using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for RAR → Minecraft pack.</summary>
public sealed class RarToMcpackLogic : ConversionPairLogicBase
{
    public override string From => "rar";
    public override string To => "mcpack";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "RAR to Minecraft pack";
}
