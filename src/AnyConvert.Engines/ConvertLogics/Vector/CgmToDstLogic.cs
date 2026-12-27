using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for CGM → DST.</summary>
public sealed class CgmToDstLogic : ConversionPairLogicBase
{
    public override string From => "cgm";
    public override string To => "dst";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "CGM to DST";
}
