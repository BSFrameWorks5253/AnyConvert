using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for Minecraft add-on → GZ.</summary>
public sealed class McaddonToGzLogic : ConversionPairLogicBase
{
    public override string From => "mcaddon";
    public override string To => "gz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "Minecraft add-on to GZ";
}
