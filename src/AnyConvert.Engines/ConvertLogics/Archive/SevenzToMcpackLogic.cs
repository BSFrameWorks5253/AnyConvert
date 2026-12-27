using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for 7Z → Minecraft pack.</summary>
public sealed class SevenzToMcpackLogic : ConversionPairLogicBase
{
    public override string From => "7z";
    public override string To => "mcpack";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "7Z to Minecraft pack";
}
