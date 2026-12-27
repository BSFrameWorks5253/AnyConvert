using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for ZST → GZ.</summary>
public sealed class ZstToGzLogic : ConversionPairLogicBase
{
    public override string From => "zst";
    public override string To => "gz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "ZST to GZ";
}
