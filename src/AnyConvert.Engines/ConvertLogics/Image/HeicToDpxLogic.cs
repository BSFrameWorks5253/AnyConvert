using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for HEIC → DPX.</summary>
public sealed class HeicToDpxLogic : ConversionPairLogicBase
{
    public override string From => "heic";
    public override string To => "dpx";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "HEIC to DPX";
}
