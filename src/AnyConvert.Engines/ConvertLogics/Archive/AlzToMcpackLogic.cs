using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for ALZ → Minecraft pack.</summary>
public sealed class AlzToMcpackLogic : ConversionPairLogicBase
{
    public override string From => "alz";
    public override string To => "mcpack";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "ALZ to Minecraft pack";
}
