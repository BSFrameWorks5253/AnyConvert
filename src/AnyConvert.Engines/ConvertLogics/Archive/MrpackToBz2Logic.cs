using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for Modrinth modpack → BZ2.</summary>
public sealed class MrpackToBz2Logic : ConversionPairLogicBase
{
    public override string From => "mrpack";
    public override string To => "bz2";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "Modrinth modpack to BZ2";
}
