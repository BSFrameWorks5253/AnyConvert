using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for Modrinth modpack → XZ.</summary>
public sealed class MrpackToXzLogic : ConversionPairLogicBase
{
    public override string From => "mrpack";
    public override string To => "xz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "Modrinth modpack to XZ";
}
