using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for XZ → Minecraft world.</summary>
public sealed class XzToMcworldLogic : ConversionPairLogicBase
{
    public override string From => "xz";
    public override string To => "mcworld";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "XZ to Minecraft world";
}
