using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for Minecraft pack → GZ.</summary>
public sealed class McpackToGzLogic : ConversionPairLogicBase
{
    public override string From => "mcpack";
    public override string To => "gz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "Minecraft pack to GZ";
}
