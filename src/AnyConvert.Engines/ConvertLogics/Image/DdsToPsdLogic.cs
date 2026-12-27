using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for DDS → PSD.</summary>
public sealed class DdsToPsdLogic : ConversionPairLogicBase
{
    public override string From => "dds";
    public override string To => "psd";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "DDS to PSD";
}
