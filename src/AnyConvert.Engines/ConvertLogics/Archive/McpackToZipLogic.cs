using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for Minecraft pack → ZIP.</summary>
public sealed class McpackToZipLogic : ConversionPairLogicBase
{
    public override string From => "mcpack";
    public override string To => "zip";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "Minecraft pack to ZIP";
}
