using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for HEIC → PSD.</summary>
public sealed class HeicToPsdLogic : ConversionPairLogicBase
{
    public override string From => "heic";
    public override string To => "psd";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "HEIC to PSD";
}
