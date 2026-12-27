using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for TAR.GZ → Minecraft world.</summary>
public sealed class TgzToMcworldLogic : ConversionPairLogicBase
{
    public override string From => "tgz";
    public override string To => "mcworld";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "TAR.GZ to Minecraft world";
}
