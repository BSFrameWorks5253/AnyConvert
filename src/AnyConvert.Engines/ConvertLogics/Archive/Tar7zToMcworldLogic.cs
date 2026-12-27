using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for TAR.7Z → Minecraft world.</summary>
public sealed class Tar7zToMcworldLogic : ConversionPairLogicBase
{
    public override string From => "tar7z";
    public override string To => "mcworld";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "TAR.7Z to Minecraft world";
}
