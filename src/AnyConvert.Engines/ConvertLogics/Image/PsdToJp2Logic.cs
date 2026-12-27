using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PSD → JPEG 2000.</summary>
public sealed class PsdToJp2Logic : ConversionPairLogicBase
{
    public override string From => "psd";
    public override string To => "jp2";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PSD to JPEG 2000";
}
