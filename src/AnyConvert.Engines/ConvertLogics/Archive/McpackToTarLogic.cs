using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for Minecraft pack → TAR.</summary>
public sealed class McpackToTarLogic : ConversionPairLogicBase
{
    public override string From => "mcpack";
    public override string To => "tar";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "Minecraft pack to TAR";
}
