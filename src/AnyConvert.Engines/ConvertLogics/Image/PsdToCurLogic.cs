using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PSD → CUR.</summary>
public sealed class PsdToCurLogic : ConversionPairLogicBase
{
    public override string From => "psd";
    public override string To => "cur";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PSD to CUR";
}
