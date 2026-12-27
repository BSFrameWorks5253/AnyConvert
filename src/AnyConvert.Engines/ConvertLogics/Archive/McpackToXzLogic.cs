using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for Minecraft pack → XZ.</summary>
public sealed class McpackToXzLogic : ConversionPairLogicBase
{
    public override string From => "mcpack";
    public override string To => "xz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "Minecraft pack to XZ";
}
