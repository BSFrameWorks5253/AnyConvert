using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for ICO → PSD.</summary>
public sealed class IcoToPsdLogic : ConversionPairLogicBase
{
    public override string From => "ico";
    public override string To => "psd";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "ICO to PSD";
}
