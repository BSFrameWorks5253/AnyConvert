using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for PES → WMF.</summary>
public sealed class PesToWmfLogic : ConversionPairLogicBase
{
    public override string From => "pes";
    public override string To => "wmf";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "PES to WMF";
}
