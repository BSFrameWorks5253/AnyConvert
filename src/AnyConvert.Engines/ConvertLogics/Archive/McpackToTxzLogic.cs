using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for Minecraft pack → TAR.XZ.</summary>
public sealed class McpackToTxzLogic : ConversionPairLogicBase
{
    public override string From => "mcpack";
    public override string To => "txz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "Minecraft pack to TAR.XZ";
}
