using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for SGI → PSD.</summary>
public sealed class SgiToPsdLogic : ConversionPairLogicBase
{
    public override string From => "sgi";
    public override string To => "psd";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "SGI to PSD";
}
