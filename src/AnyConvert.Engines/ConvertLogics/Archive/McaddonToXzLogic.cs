using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for Minecraft add-on → XZ.</summary>
public sealed class McaddonToXzLogic : ConversionPairLogicBase
{
    public override string From => "mcaddon";
    public override string To => "xz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "Minecraft add-on to XZ";
}
