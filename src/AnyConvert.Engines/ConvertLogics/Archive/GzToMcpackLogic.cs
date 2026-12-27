using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for GZ → Minecraft pack.</summary>
public sealed class GzToMcpackLogic : ConversionPairLogicBase
{
    public override string From => "gz";
    public override string To => "mcpack";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "GZ to Minecraft pack";
}
