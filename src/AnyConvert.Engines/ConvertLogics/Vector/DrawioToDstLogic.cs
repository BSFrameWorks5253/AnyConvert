using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for draw.io diagram → DST.</summary>
public sealed class DrawioToDstLogic : ConversionPairLogicBase
{
    public override string From => "drawio";
    public override string To => "dst";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "draw.io diagram to DST";
}
