using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for IFF ILBM (Deluxe Paint) → ICO.</summary>
public sealed class IlbmToIcoLogic : ConversionPairLogicBase
{
    public override string From => "ilbm";
    public override string To => "ico";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "IFF ILBM (Deluxe Paint) to ICO";
}
