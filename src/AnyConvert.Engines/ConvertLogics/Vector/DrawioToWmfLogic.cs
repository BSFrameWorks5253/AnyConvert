using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for draw.io diagram → WMF.</summary>
public sealed class DrawioToWmfLogic : ConversionPairLogicBase
{
    public override string From => "drawio";
    public override string To => "wmf";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "draw.io diagram to WMF";
}
