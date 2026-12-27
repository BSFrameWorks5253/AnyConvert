using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Model3D;

/// <summary>Conversion logic script for Source model (MDL) → OBJ.</summary>
public sealed class MdlToObjLogic : ConversionPairLogicBase
{
    public override string From => "mdl";
    public override string To => "obj";
    public override FormatCategory Category => FormatCategory.Model3D;
    public override string DisplayName => "Source model (MDL) to OBJ";
}
