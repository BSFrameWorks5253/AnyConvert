using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for WBMP → PSD.</summary>
public sealed class WbmpToPsdLogic : ConversionPairLogicBase
{
    public override string From => "wbmp";
    public override string To => "psd";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "WBMP to PSD";
}
