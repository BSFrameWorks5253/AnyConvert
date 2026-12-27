using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for RPM → Minecraft pack.</summary>
public sealed class RpmToMcpackLogic : ConversionPairLogicBase
{
    public override string From => "rpm";
    public override string To => "mcpack";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "RPM to Minecraft pack";
}
