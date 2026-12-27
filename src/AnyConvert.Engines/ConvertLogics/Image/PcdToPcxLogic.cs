using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Photo CD → PCX.</summary>
public sealed class PcdToPcxLogic : ConversionPairLogicBase
{
    public override string From => "pcd";
    public override string To => "pcx";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Photo CD to PCX";
}
