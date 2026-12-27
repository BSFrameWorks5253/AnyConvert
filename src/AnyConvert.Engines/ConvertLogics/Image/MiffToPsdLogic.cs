using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for MIFF → PSD.</summary>
public sealed class MiffToPsdLogic : ConversionPairLogicBase
{
    public override string From => "miff";
    public override string To => "psd";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "MIFF to PSD";
}
