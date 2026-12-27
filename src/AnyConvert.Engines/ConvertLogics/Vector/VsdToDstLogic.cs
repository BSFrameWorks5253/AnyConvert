using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for VSD → DST.</summary>
public sealed class VsdToDstLogic : ConversionPairLogicBase
{
    public override string From => "vsd";
    public override string To => "dst";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "VSD to DST";
}
