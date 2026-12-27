using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for XPM → PSD.</summary>
public sealed class XpmToPsdLogic : ConversionPairLogicBase
{
    public override string From => "xpm";
    public override string To => "psd";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "XPM to PSD";
}
