using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for PES → DST.</summary>
public sealed class PesToDstLogic : ConversionPairLogicBase
{
    public override string From => "pes";
    public override string To => "dst";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "PES to DST";
}
