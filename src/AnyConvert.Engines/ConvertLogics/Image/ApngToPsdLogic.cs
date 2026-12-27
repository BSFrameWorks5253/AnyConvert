using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for APNG → PSD.</summary>
public sealed class ApngToPsdLogic : ConversionPairLogicBase
{
    public override string From => "apng";
    public override string To => "psd";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "APNG to PSD";
}
