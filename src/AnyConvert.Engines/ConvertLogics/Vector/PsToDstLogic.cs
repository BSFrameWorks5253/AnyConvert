using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for PS → DST.</summary>
public sealed class PsToDstLogic : ConversionPairLogicBase
{
    public override string From => "ps";
    public override string To => "dst";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "PS to DST";
}
