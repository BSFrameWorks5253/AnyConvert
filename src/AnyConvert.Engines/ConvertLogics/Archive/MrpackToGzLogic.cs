using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for Modrinth modpack → GZ.</summary>
public sealed class MrpackToGzLogic : ConversionPairLogicBase
{
    public override string From => "mrpack";
    public override string To => "gz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "Modrinth modpack to GZ";
}
