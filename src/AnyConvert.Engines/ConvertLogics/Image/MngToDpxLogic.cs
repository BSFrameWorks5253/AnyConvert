using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for MNG → DPX.</summary>
public sealed class MngToDpxLogic : ConversionPairLogicBase
{
    public override string From => "mng";
    public override string To => "dpx";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "MNG to DPX";
}
