using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for Minecraft pack → Garry's Mod addon (GMA).</summary>
public sealed class McpackToGmaLogic : ConversionPairLogicBase
{
    public override string From => "mcpack";
    public override string To => "gma";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "Minecraft pack to Garry's Mod addon (GMA)";
}
