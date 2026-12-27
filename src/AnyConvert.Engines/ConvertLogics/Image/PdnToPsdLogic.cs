using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Paint.NET (PDN) → PSD.</summary>
public sealed class PdnToPsdLogic : ConversionPairLogicBase
{
    public override string From => "pdn";
    public override string To => "psd";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Paint.NET (PDN) to PSD";
}
