using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for Minecraft pack → TAR.GZ.</summary>
public sealed class McpackToTgzLogic : ConversionPairLogicBase
{
    public override string From => "mcpack";
    public override string To => "tgz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "Minecraft pack to TAR.GZ";
}
