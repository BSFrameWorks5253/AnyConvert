using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for JPG → PSD.</summary>
public sealed class JpgToPsdLogic : ConversionPairLogicBase
{
    public override string From => "jpg";
    public override string To => "psd";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "JPG to PSD";
}
