using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for LZ → Modrinth modpack.</summary>
public sealed class LzToMrpackLogic : ConversionPairLogicBase
{
    public override string From => "lz";
    public override string To => "mrpack";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "LZ to Modrinth modpack";
}
