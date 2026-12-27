using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for XPM → PSB.</summary>
public sealed class XpmToPsbLogic : ConversionPairLogicBase
{
    public override string From => "xpm";
    public override string To => "psb";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "XPM to PSB";
}
