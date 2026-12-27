using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for XPM → DDS.</summary>
public sealed class XpmToDdsLogic : ConversionPairLogicBase
{
    public override string From => "xpm";
    public override string To => "dds";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "XPM to DDS";
}
