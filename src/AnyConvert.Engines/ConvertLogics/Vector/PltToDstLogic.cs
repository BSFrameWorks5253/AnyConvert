using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for PLT → DST.</summary>
public sealed class PltToDstLogic : ConversionPairLogicBase
{
    public override string From => "plt";
    public override string To => "dst";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "PLT to DST";
}
