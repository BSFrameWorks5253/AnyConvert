using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PSD → DDS.</summary>
public sealed class PsdToDdsLogic : ConversionPairLogicBase
{
    public override string From => "psd";
    public override string To => "dds";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PSD to DDS";
}
