using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for Modrinth modpack → TAR.BZ2.</summary>
public sealed class MrpackToTbz2Logic : ConversionPairLogicBase
{
    public override string From => "mrpack";
    public override string To => "tbz2";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "Modrinth modpack to TAR.BZ2";
}
