using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for APKS (Android split APKs) → Minecraft pack.</summary>
public sealed class ApksToMcpackLogic : ConversionPairLogicBase
{
    public override string From => "apks";
    public override string To => "mcpack";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "APKS (Android split APKs) to Minecraft pack";
}
