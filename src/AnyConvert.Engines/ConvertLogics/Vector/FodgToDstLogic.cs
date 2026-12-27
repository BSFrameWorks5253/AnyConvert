using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for FODG → DST.</summary>
public sealed class FodgToDstLogic : ConversionPairLogicBase
{
    public override string From => "fodg";
    public override string To => "dst";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "FODG to DST";
}
