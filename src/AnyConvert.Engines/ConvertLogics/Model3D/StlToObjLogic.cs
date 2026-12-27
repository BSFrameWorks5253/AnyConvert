using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Model3D;

/// <summary>Conversion logic script for STL → OBJ.</summary>
public sealed class StlToObjLogic : ConversionPairLogicBase
{
    public override string From => "stl";
    public override string To => "obj";
    public override FormatCategory Category => FormatCategory.Model3D;
    public override string DisplayName => "STL to OBJ";
}
