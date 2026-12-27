using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Aseprite → PSD.</summary>
public sealed class AsepriteToPsdLogic : ConversionPairLogicBase
{
    public override string From => "aseprite";
    public override string To => "psd";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Aseprite to PSD";
}
