using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for IFF ILBM (Deluxe Paint) → PSB.</summary>
public sealed class IlbmToPsbLogic : ConversionPairLogicBase
{
    public override string From => "ilbm";
    public override string To => "psb";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "IFF ILBM (Deluxe Paint) to PSB";
}
