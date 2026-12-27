using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for IFF ILBM (Deluxe Paint) → DPX.</summary>
public sealed class IlbmToDpxLogic : ConversionPairLogicBase
{
    public override string From => "ilbm";
    public override string To => "dpx";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "IFF ILBM (Deluxe Paint) to DPX";
}
