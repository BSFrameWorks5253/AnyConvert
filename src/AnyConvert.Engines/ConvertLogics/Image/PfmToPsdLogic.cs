using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PFM → PSD.</summary>
public sealed class PfmToPsdLogic : ConversionPairLogicBase
{
    public override string From => "pfm";
    public override string To => "psd";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PFM to PSD";
}
