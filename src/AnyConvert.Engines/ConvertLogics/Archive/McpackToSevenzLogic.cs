using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for Minecraft pack → 7Z.</summary>
public sealed class McpackToSevenzLogic : ConversionPairLogicBase
{
    public override string From => "mcpack";
    public override string To => "7z";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "Minecraft pack to 7Z";
}
