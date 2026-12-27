using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for XZ → Minecraft pack.</summary>
public sealed class XzToMcpackLogic : ConversionPairLogicBase
{
    public override string From => "xz";
    public override string To => "mcpack";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "XZ to Minecraft pack";
}
