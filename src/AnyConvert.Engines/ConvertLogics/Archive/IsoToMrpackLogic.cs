using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for ISO → Modrinth modpack.</summary>
public sealed class IsoToMrpackLogic : ConversionPairLogicBase
{
    public override string From => "iso";
    public override string To => "mrpack";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "ISO to Modrinth modpack";
}
