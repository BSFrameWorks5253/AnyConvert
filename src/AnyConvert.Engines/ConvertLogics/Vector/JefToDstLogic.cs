using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for JEF → DST.</summary>
public sealed class JefToDstLogic : ConversionPairLogicBase
{
    public override string From => "jef";
    public override string To => "dst";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "JEF to DST";
}
