using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for ODG → DST.</summary>
public sealed class OdgToDstLogic : ConversionPairLogicBase
{
    public override string From => "odg";
    public override string To => "dst";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "ODG to DST";
}
