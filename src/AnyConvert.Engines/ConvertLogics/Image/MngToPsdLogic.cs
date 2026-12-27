using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for MNG → PSD.</summary>
public sealed class MngToPsdLogic : ConversionPairLogicBase
{
    public override string From => "mng";
    public override string To => "psd";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "MNG to PSD";
}
