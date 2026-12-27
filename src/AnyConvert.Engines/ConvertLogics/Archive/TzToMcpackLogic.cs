using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for TAR.Z → Minecraft pack.</summary>
public sealed class TzToMcpackLogic : ConversionPairLogicBase
{
    public override string From => "tz";
    public override string To => "mcpack";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "TAR.Z to Minecraft pack";
}
