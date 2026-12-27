using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for MNG → DDS.</summary>
public sealed class MngToDdsLogic : ConversionPairLogicBase
{
    public override string From => "mng";
    public override string To => "dds";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "MNG to DDS";
}
