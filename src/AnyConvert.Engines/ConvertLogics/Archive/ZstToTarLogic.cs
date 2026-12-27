using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for ZST → TAR.</summary>
public sealed class ZstToTarLogic : ConversionPairLogicBase
{
    public override string From => "zst";
    public override string To => "tar";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "ZST to TAR";
}
