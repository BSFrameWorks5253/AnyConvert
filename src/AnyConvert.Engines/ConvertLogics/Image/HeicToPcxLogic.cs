using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for HEIC → PCX.</summary>
public sealed class HeicToPcxLogic : ConversionPairLogicBase
{
    public override string From => "heic";
    public override string To => "pcx";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "HEIC to PCX";
}
