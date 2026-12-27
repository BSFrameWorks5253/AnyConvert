using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for Minecraft add-on → 7Z.</summary>
public sealed class McaddonToSevenzLogic : ConversionPairLogicBase
{
    public override string From => "mcaddon";
    public override string To => "7z";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "Minecraft add-on to 7Z";
}
