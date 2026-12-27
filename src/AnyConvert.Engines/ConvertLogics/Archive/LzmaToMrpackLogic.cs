using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for LZMA → Modrinth modpack.</summary>
public sealed class LzmaToMrpackLogic : ConversionPairLogicBase
{
    public override string From => "lzma";
    public override string To => "mrpack";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "LZMA to Modrinth modpack";
}
