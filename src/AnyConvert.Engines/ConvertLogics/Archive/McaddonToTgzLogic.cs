using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for Minecraft add-on → TAR.GZ.</summary>
public sealed class McaddonToTgzLogic : ConversionPairLogicBase
{
    public override string From => "mcaddon";
    public override string To => "tgz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "Minecraft add-on to TAR.GZ";
}
