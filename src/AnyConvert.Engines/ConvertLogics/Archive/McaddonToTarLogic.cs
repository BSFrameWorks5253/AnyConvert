using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for Minecraft add-on → TAR.</summary>
public sealed class McaddonToTarLogic : ConversionPairLogicBase
{
    public override string From => "mcaddon";
    public override string To => "tar";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "Minecraft add-on to TAR";
}
