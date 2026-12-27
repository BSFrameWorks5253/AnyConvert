using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for Modrinth modpack → TAR.GZ.</summary>
public sealed class MrpackToTgzLogic : ConversionPairLogicBase
{
    public override string From => "mrpack";
    public override string To => "tgz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "Modrinth modpack to TAR.GZ";
}
