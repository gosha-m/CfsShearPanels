using System.Xml.Serialization;

namespace CfsShearPanels {
    [XmlRoot(ElementName = "OverHangUniformLoadIB1bArrowMargin")]
    public class OverHangUniformLoadIB1bArrowMargin {

        [XmlElement(ElementName = "Left")]
        public int Left { get; set; }

        [XmlElement(ElementName = "Top")]
        public int Top { get; set; }

        [XmlElement(ElementName = "Right")]
        public int Right { get; set; }

        [XmlElement(ElementName = "Bottom")]
        public int Bottom { get; set; }
    }

    [XmlRoot(ElementName = "SpanUniformLoadIB2bArrowMargin")]
    public class SpanUniformLoadIB2bArrowMargin {

        [XmlElement(ElementName = "Left")]
        public int Left { get; set; }

        [XmlElement(ElementName = "Top")]
        public int Top { get; set; }

        [XmlElement(ElementName = "Right")]
        public int Right { get; set; }

        [XmlElement(ElementName = "Bottom")]
        public int Bottom { get; set; }
    }

    [XmlRoot(ElementName = "SpanUniformLoadIB3bArrowMargin")]
    public class SpanUniformLoadIB3bArrowMargin {

        [XmlElement(ElementName = "Left")]
        public int Left { get; set; }

        [XmlElement(ElementName = "Top")]
        public int Top { get; set; }

        [XmlElement(ElementName = "Right")]
        public int Right { get; set; }

        [XmlElement(ElementName = "Bottom")]
        public int Bottom { get; set; }
    }

    [XmlRoot(ElementName = "SpanUniformLoadIB4bArrowMargin")]
    public class SpanUniformLoadIB4bArrowMargin {

        [XmlElement(ElementName = "Left")]
        public int Left { get; set; }

        [XmlElement(ElementName = "Top")]
        public int Top { get; set; }

        [XmlElement(ElementName = "Right")]
        public int Right { get; set; }

        [XmlElement(ElementName = "Bottom")]
        public int Bottom { get; set; }
    }

    [XmlRoot(ElementName = "OverHangUniformLoadIB5bArrowMargin")]
    public class OverHangUniformLoadIB5bArrowMargin {

        [XmlElement(ElementName = "Left")]
        public int Left { get; set; }

        [XmlElement(ElementName = "Top")]
        public int Top { get; set; }

        [XmlElement(ElementName = "Right")]
        public int Right { get; set; }

        [XmlElement(ElementName = "Bottom")]
        public int Bottom { get; set; }
    }

    [XmlRoot(ElementName = "ArrowMargin")]
    public class ArrowMargin {

        [XmlElement(ElementName = "Left")]
        public int Left { get; set; }

        [XmlElement(ElementName = "Top")]
        public int Top { get; set; }

        [XmlElement(ElementName = "Right")]
        public int Right { get; set; }

        [XmlElement(ElementName = "Bottom")]
        public int Bottom { get; set; }
    }

    [XmlRoot(ElementName = "MomentLoadMargin")]
    public class MomentLoadMargin {

        [XmlElement(ElementName = "Left")]
        public int Left { get; set; }

        [XmlElement(ElementName = "Top")]
        public int Top { get; set; }

        [XmlElement(ElementName = "Right")]
        public int Right { get; set; }

        [XmlElement(ElementName = "Bottom")]
        public int Bottom { get; set; }
    }

    [XmlRoot(ElementName = "FlexBracingInput")]
    public class FlexBracingInput {

        [XmlElement(ElementName = "BeamMode")]
        public string? BeamMode { get; set; }

        [XmlElement(ElementName = "SelectedLeftSpan")]
        public string? SelectedLeftSpan { get; set; }

        [XmlElement(ElementName = "SelectedRightSpan")]
        public string? SelectedRightSpan { get; set; }

        [XmlElement(ElementName = "SelectedRightCantilever")]
        public string? SelectedRightCantilever { get; set; }

        [XmlElement(ElementName = "SelectedLeftCantilever")]
        public string? SelectedLeftCantilever { get; set; }

        [XmlElement(ElementName = "SelectedCenterSpan")]
        public string? SelectedCenterSpan { get; set; }

        [XmlElement(ElementName = "SelectedCmFlexuralAxial")]
        public string? SelectedCmFlexuralAxial { get; set; }

        [XmlElement(ElementName = "SelectedR1ConnectorValue")]
        public string? SelectedR1ConnectorValue { get; set; }

        [XmlElement(ElementName = "SelectedR2ConnectorValue")]
        public string? SelectedR2ConnectorValue { get; set; }

        [XmlElement(ElementName = "SelectedR3ConnectorValue")]
        public string? SelectedR3ConnectorValue { get; set; }

        [XmlElement(ElementName = "SelectedR4ConnectorValue")]
        public string? SelectedR4ConnectorValue { get; set; }

        [XmlElement(ElementName = "SelectedBraceSettings")]
        public string? SelectedBraceSettings { get; set; }

        [XmlElement(ElementName = "SelectedUniformLoadSettings")]
        public bool SelectedUniformLoadSettings { get; set; }

        [XmlElement(ElementName = "SelectedTwoPercentRule")]
        public bool SelectedTwoPercentRule { get; set; }
    }

    [XmlRoot(ElementName = "DistortionalBucklingInput")]
    public class DistortionalBucklingInput {

        [XmlElement(ElementName = "LeftSpanKPhiFlexure")]
        public int LeftSpanKPhiFlexure { get; set; }

        [XmlElement(ElementName = "LeftSpanKPhiAxial")]
        public int LeftSpanKPhiAxial { get; set; }

        [XmlElement(ElementName = "SelectedLeftSpanLm")]
        public string? SelectedLeftSpanLm { get; set; }

        [XmlElement(ElementName = "LeftCantileverKPhiFlexure")]
        public int LeftCantileverKPhiFlexure { get; set; }

        [XmlElement(ElementName = "LeftCantileverKPhiAxial")]
        public int LeftCantileverKPhiAxial { get; set; }

        [XmlElement(ElementName = "SelectedLeftCantileverLm")]
        public string? SelectedLeftCantileverLm { get; set; }

        [XmlElement(ElementName = "RightSpanKPhiFlexure")]
        public int RightSpanKPhiFlexure { get; set; }

        [XmlElement(ElementName = "RightSpanKPhiAxial")]
        public int RightSpanKPhiAxial { get; set; }

        [XmlElement(ElementName = "SelectedRightSpanLm")]
        public string? SelectedRightSpanLm { get; set; }

        [XmlElement(ElementName = "RightCantileverKPhiFlexure")]
        public int RightCantileverKPhiFlexure { get; set; }

        [XmlElement(ElementName = "RightCantileverKPhiAxial")]
        public int RightCantileverKPhiAxial { get; set; }

        [XmlElement(ElementName = "SelectedRightCantileverLm")]
        public string? SelectedRightCantileverLm { get; set; }

        [XmlElement(ElementName = "CenterSpanKPhiFlexure")]
        public int CenterSpanKPhiFlexure { get; set; }

        [XmlElement(ElementName = "CenterSpanKPhiAxial")]
        public int CenterSpanKPhiAxial { get; set; }

        [XmlElement(ElementName = "SelectedCenterSpanLm")]
        public string? SelectedCenterSpanLm { get; set; }
    }

    [XmlRoot(ElementName = "BearingLengthInput")]
    public class BearingLengthInput {

        [XmlElement(ElementName = "SelectedR1")]
        public string? SelectedR1 { get; set; }

        [XmlElement(ElementName = "SelectedR4")]
        public string? SelectedR4 { get; set; }

        [XmlElement(ElementName = "SelectedR2")]
        public string? SelectedR2 { get; set; }

        [XmlElement(ElementName = "SelectedR3")]
        public string? SelectedR3 { get; set; }

        [XmlElement(ElementName = "IsR1Punched")]
        public bool IsR1Punched { get; set; }

        [XmlElement(ElementName = "IsR2Punched")]
        public bool IsR2Punched { get; set; }

        [XmlElement(ElementName = "IsR3Punched")]
        public bool IsR3Punched { get; set; }

        [XmlElement(ElementName = "IsR4Punched")]
        public bool IsR4Punched { get; set; }
    }

    [XmlRoot(ElementName = "TorsionInput")]
    public class TorsionInput {

        [XmlElement(ElementName = "LeftSpan")]
        public int LeftSpan { get; set; }

        [XmlElement(ElementName = "IsChecked")]
        public bool IsChecked { get; set; }

        [XmlElement(ElementName = "LeftCantilever")]
        public int LeftCantilever { get; set; }

        [XmlElement(ElementName = "RightSpan")]
        public int RightSpan { get; set; }

        [XmlElement(ElementName = "RightCantilever")]
        public int RightCantilever { get; set; }

        [XmlElement(ElementName = "CenterSpan")]
        public int CenterSpan { get; set; }
    }

    [XmlRoot(ElementName = "AxialLoadInput")]
    public class AxialLoadInput {

        [XmlElement(ElementName = "SelectedInterConnectionSpacing")]
        public string? SelectedInterConnectionSpacing { get; set; }

        [XmlElement(ElementName = "RepeatLoad")]
        public bool RepeatLoad { get; set; }

        [XmlElement(ElementName = "KyLyEqualsKtLt")]
        public bool KyLyEqualsKtLt { get; set; }

        [XmlElement(ElementName = "LeftCantilever")]
        public int LeftCantilever { get; set; }

        [XmlElement(ElementName = "RightCantilever")]
        public int RightCantilever { get; set; }

        [XmlElement(ElementName = "LeftSpan")]
        public int LeftSpan { get; set; }

        [XmlElement(ElementName = "RightSpan")]
        public int RightSpan { get; set; }

        [XmlElement(ElementName = "CenterSpan")]
        public int CenterSpan { get; set; }

        [XmlElement(ElementName = "IsGravityLoadApplied")]
        public bool IsGravityLoadApplied { get; set; }

        [XmlElement(ElementName = "SelectedLeftSpanKtLt")]
        public string? SelectedLeftSpanKtLt { get; set; }

        [XmlElement(ElementName = "SelectedLeftCantileverKyLy")]
        public string? SelectedLeftCantileverKyLy { get; set; }

        [XmlElement(ElementName = "SelectedLeftCantileverKtLt")]
        public string? SelectedLeftCantileverKtLt { get; set; }

        [XmlElement(ElementName = "SelectedRightSpanKtLt")]
        public string? SelectedRightSpanKtLt { get; set; }

        [XmlElement(ElementName = "SelectedRightCantileverKyLy")]
        public string? SelectedRightCantileverKyLy { get; set; }

        [XmlElement(ElementName = "SelectedRightCantileverKtLt")]
        public string? SelectedRightCantileverKtLt { get; set; }

        [XmlElement(ElementName = "SelectedCenterSpanKyLy")]
        public string? SelectedCenterSpanKyLy { get; set; }

        [XmlElement(ElementName = "SelectedCenterSpanKtLt")]
        public string? SelectedCenterSpanKtLt { get; set; }
    }

    [XmlRoot(ElementName = "beamViewModel")]
    public class BeamViewModel {

        [XmlElement(ElementName = "SelectedBeamConnectors")]
        public SelectedBeamConnectors? SelectedBeamConnectors { get; set; }

        [XmlElement(ElementName = "IsNeedToPreservePreviousSelection_BeamConnector")]
        public bool IsNeedToPreservePreviousSelectionBeamConnector { get; set; }

        [XmlElement(ElementName = "IsNeedToInvokeRefreshConnectorBinding")]
        public bool IsNeedToInvokeRefreshConnectorBinding { get; set; }

        [XmlElement(ElementName = "IsNeedToInvokeBeamCalculator")]
        public bool IsNeedToInvokeBeamCalculator { get; set; }

        [XmlElement(ElementName = "IsRefreshConnectorBindingNotInvokedFromPointLoad")]
        public bool IsRefreshConnectorBindingNotInvokedFromPointLoad { get; set; }

        [XmlElement(ElementName = "IsRefreshConnectorBindingNotInvokedFromSpanChanged")]
        public bool IsRefreshConnectorBindingNotInvokedFromSpanChanged { get; set; }

        [XmlElement(ElementName = "SelectedWindModule")]
        public object? SelectedWindModule { get; set; }

        [XmlElement(ElementName = "SelectedLoadCondition")]
        public string? SelectedLoadCondition { get; set; }

        [XmlElement(ElementName = "TOParaPet")]
        public object? TOParaPet { get; set; }

        [XmlElement(ElementName = "SelectedWindModuleSpan")]
        public object? SelectedWindModuleSpan { get; set; }

        [XmlElement(ElementName = "SelectedWindModuleCantilever")]
        public object? SelectedWindModuleCantilever { get; set; }

        [XmlElement(ElementName = "TOParapetHeight")]
        public object? TOParapetHeight { get; set; }

        [XmlElement(ElementName = "IsImportedFromWindModule")]
        public bool IsImportedFromWindModule { get; set; }

        [XmlElement(ElementName = "IsImportedFromWindModuleEnabled")]
        public bool IsImportedFromWindModuleEnabled { get; set; }

        [XmlElement(ElementName = "IsParapetChecked")]
        public bool IsParapetChecked { get; set; }

        [XmlElement(ElementName = "IsConnectorR1Fail")]
        public bool IsConnectorR1Fail { get; set; }

        [XmlElement(ElementName = "IsConnectorR2Fail")]
        public bool IsConnectorR2Fail { get; set; }

        [XmlElement(ElementName = "IsConnectorR3Fail")]
        public bool IsConnectorR3Fail { get; set; }

        [XmlElement(ElementName = "IsConnectorR4Fail")]
        public bool IsConnectorR4Fail { get; set; }

        [XmlElement(ElementName = "IsR1ConnectorVisible")]
        public bool IsR1ConnectorVisible { get; set; }

        [XmlElement(ElementName = "IsR2ConnectorVisible")]
        public bool IsR2ConnectorVisible { get; set; }

        [XmlElement(ElementName = "IsR3ConnectorVisible")]
        public bool IsR3ConnectorVisible { get; set; }

        [XmlElement(ElementName = "IsR4ConnectorVisible")]
        public bool IsR4ConnectorVisible { get; set; }
    }

    [XmlRoot(ElementName = "CommonViewModel")]
    public class CommonViewModel {

        [XmlElement(ElementName = "ModelName")]
        public string? ModelName { get; set; }

        [XmlElement(ElementName = "LengthConversion")]
        public int LengthConversion { get; set; }

        [XmlElement(ElementName = "SpanConversion")]
        public int SpanConversion { get; set; }

        [XmlElement(ElementName = "UniformLoadConversion")]
        public int UniformLoadConversion { get; set; }

        [XmlElement(ElementName = "StressConversion")]
        public int StressConversion { get; set; }

        [XmlElement(ElementName = "MomentConversion")]
        public int MomentConversion { get; set; }

        [XmlElement(ElementName = "MomentConversion2")]
        public int MomentConversion2 { get; set; }

        [XmlElement(ElementName = "ForceConversion")]
        public int ForceConversion { get; set; }

        [XmlElement(ElementName = "PressureConversion")]
        public int PressureConversion { get; set; }

        [XmlElement(ElementName = "BigUniformLoadConversion")]
        public int BigUniformLoadConversion { get; set; }

        [XmlElement(ElementName = "UnifTorsionConversion")]
        public int UnifTorsionConversion { get; set; }

        [XmlElement(ElementName = "TorqueConversion")]
        public int TorqueConversion { get; set; }

        [XmlElement(ElementName = "IsLoaded")]
        public bool IsLoaded { get; set; }

        [XmlElement(ElementName = "IsPunched")]
        public bool IsPunched { get; set; }

        [XmlElement(ElementName = "IsSpanChangeComplete")]
        public bool IsSpanChangeComplete { get; set; }

        [XmlElement(ElementName = "IsTopOverhangChangeComplete")]
        public bool IsTopOverhangChangeComplete { get; set; }

        [XmlElement(ElementName = "IsBottomOverhangChangeComplete")]
        public bool IsBottomOverhangChangeComplete { get; set; }

        [XmlElement(ElementName = "WWOInterconnectionSpacingUnit")]
        public string? WWOInterconnectionSpacingUnit { get; set; }

        [XmlElement(ElementName = "LengthUnit")]
        public string? LengthUnit { get; set; }

        [XmlElement(ElementName = "FcUnit")]
        public string? FcUnit { get; set; }

        [XmlElement(ElementName = "ThicknessUnit")]
        public string? ThicknessUnit { get; set; }

        [XmlElement(ElementName = "IsCustomizeName")]
        public bool IsCustomizeName { get; set; }

        [XmlElement(ElementName = "IsModalNameChanged")]
        public bool IsModalNameChanged { get; set; }

        [XmlElement(ElementName = "StressUnit")]
        public string? StressUnit { get; set; }

        [XmlElement(ElementName = "MomentUnit")]
        public string? MomentUnit { get; set; }

        [XmlElement(ElementName = "MomentUnit2")]
        public string? MomentUnit2 { get; set; }

        [XmlElement(ElementName = "UniformLoadUnit")]
        public string? UniformLoadUnit { get; set; }

        [XmlElement(ElementName = "UniformLoadBeamUnit")]
        public string? UniformLoadBeamUnit { get; set; }

        [XmlElement(ElementName = "UniformLoadBeamImageUnit")]
        public string? UniformLoadBeamImageUnit { get; set; }

        [XmlElement(ElementName = "ForceUnit")]
        public string? ForceUnit { get; set; }

        [XmlElement(ElementName = "BigForceUnit")]
        public string? BigForceUnit { get; set; }

        [XmlElement(ElementName = "PressureUnit")]
        public string? PressureUnit { get; set; }

        [XmlElement(ElementName = "WallConnectionpPressureUnit")]
        public string? WallConnectionpPressureUnit { get; set; }

        [XmlElement(ElementName = "SelectedIndex")]
        public int SelectedIndex { get; set; }

        [XmlElement(ElementName = "SpanUnit")]
        public string? SpanUnit { get; set; }

        [XmlElement(ElementName = "KPhiUnit")]
        public string? KPhiUnit { get; set; }

        [XmlElement(ElementName = "TriAreaUnit")]
        public string? TriAreaUnit { get; set; }

        [XmlElement(ElementName = "UnifTorsionUnit")]
        public string? UnifTorsionUnit { get; set; }

        [XmlElement(ElementName = "ConcTorqueUnit")]
        public string? ConcTorqueUnit { get; set; }

        [XmlElement(ElementName = "TensionUnit")]
        public string? TensionUnit { get; set; }

        [XmlElement(ElementName = "LengthContentUnit")]
        public string? LengthContentUnit { get; set; }

        [XmlElement(ElementName = "HeightContentUnit")]
        public string? HeightContentUnit { get; set; }

        [XmlElement(ElementName = "VContentUnit")]
        public string? VContentUnit { get; set; }

        [XmlElement(ElementName = "IsEnable")]
        public bool IsEnable { get; set; }

        [XmlElement(ElementName = "IsCalculationNeed")]
        public bool IsCalculationNeed { get; set; }

        [XmlElement(ElementName = "SkipCalculations")]
        public bool SkipCalculations { get; set; }

        [XmlElement(ElementName = "HasError")]
        public string? HasError { get; set; }

        [XmlElement(ElementName = "SelectedLgBeamerConfiguration")]
        public string? SelectedLgBeamerConfiguration { get; set; }

        [XmlElement(ElementName = "SelectedSectionType")]
        public string? SelectedSectionType { get; set; }

        [XmlElement(ElementName = "SelectedInterConnectionSpacing")]
        public string? SelectedInterConnectionSpacing { get; set; }

        [XmlElement(ElementName = "SelectedSheathingParameter")]
        public string? SelectedSheathingParameter { get; set; }

        [XmlElement(ElementName = "ConnectionLoadModifier")]
        public int ConnectionLoadModifier { get; set; }

        [XmlElement(ElementName = "WallDeadLoadIB6")]
        public double WallDeadLoadIB6 { get; set; }

        [XmlElement(ElementName = "IncludedConnectorOutput_cv")]
        public bool IncludedConnectorOutputCv { get; set; }

        [XmlElement(ElementName = "IncludedRosConnectorOutput_cv")]
        public bool IncludedRosConnectorOutputCv { get; set; }

        [XmlElement(ElementName = "SelectedProtool")]
        public string? SelectedProtool { get; set; }

        [XmlElement(ElementName = "ShowSimpsonLogo")]
        public bool ShowSimpsonLogo { get; set; }

        [XmlElement(ElementName = "SelectedSection0")]
        public int SelectedSection0 { get; set; }

        [XmlElement(ElementName = "IsOpenFromFile")]
        public bool IsOpenFromFile { get; set; }

        [XmlElement(ElementName = "IsOpenFromJobFile_Connector")]
        public bool IsOpenFromJobFileConnector { get; set; }

        [XmlElement(ElementName = "IsOpenFromJobFile_FloorJoistConnector")]
        public bool IsOpenFromJobFileFloorJoistConnector { get; set; }

        [XmlElement(ElementName = "SelectedType")]
        public string? SelectedType { get; set; }

        [XmlElement(ElementName = "SelectedSection1")]
        public string? SelectedSection1 { get; set; }

        [XmlElement(ElementName = "ICSListVisibility")]
        public string? ICSListVisibility { get; set; }

        [XmlElement(ElementName = "SheathParamVisibility")]
        public string? SheathParamVisibility { get; set; }

        [XmlElement(ElementName = "SectionNameVisibility")]
        public string? SectionNameVisibility { get; set; }

        [XmlElement(ElementName = "HssListVisibility")]
        public string? HssListVisibility { get; set; }

        [XmlElement(ElementName = "DisplayScreenPropertiesVisibility")]
        public string? DisplayScreenPropertiesVisibility { get; set; }

        [XmlElement(ElementName = "SelectedhsssectionListValue")]
        public string? SelectedhsssectionListValue { get; set; }

        [XmlElement(ElementName = "IsSectionTypeEnable")]
        public bool IsSectionTypeEnable { get; set; }

        [XmlElement(ElementName = "SectionVisibility")]
        public string? SectionVisibility { get; set; }

        [XmlElement(ElementName = "SectionCustomVisibility")]
        public string? SectionCustomVisibility { get; set; }

        [XmlElement(ElementName = "CustomVisibility")]
        public string? CustomVisibility { get; set; }

        [XmlElement(ElementName = "CustomWindoeButtonVisibility")]
        public string? CustomWindoeButtonVisibility { get; set; }

        [XmlElement(ElementName = "SelectedSection2")]
        public int SelectedSection2 { get; set; }

        [XmlElement(ElementName = "SelectedMainFy")]
        public int SelectedMainFy { get; set; }

        [XmlElement(ElementName = "CodeYearLabel")]
        public string? CodeYearLabel { get; set; }

        [XmlElement(ElementName = "SectionName")]
        public string? SectionName { get; set; }

        [XmlElement(ElementName = "CodeYear")]
        public int CodeYear { get; set; }

        [XmlElement(ElementName = "StrCodeYear")]
        public int StrCodeYear { get; set; }

        [XmlElement(ElementName = "IncludedConnectorOutput")]
        public bool IncludedConnectorOutput { get; set; }

        [XmlElement(ElementName = "IncludedRosConnectorOutput")]
        public bool IncludedRosConnectorOutput { get; set; }

        [XmlElement(ElementName = "IgnoreColdWork")]
        public bool IgnoreColdWork { get; set; }

        [XmlElement(ElementName = "Punched")]
        public string? Punched { get; set; }

        [XmlElement(ElementName = "SelectedhssSection0Values")]
        public string? SelectedhssSection0Values { get; set; }

        [XmlElement(ElementName = "SelectedhssSection1Values")]
        public string? SelectedhssSection1Values { get; set; }

        [XmlElement(ElementName = "SectionTypeSetting")]
        public string? SectionTypeSetting { get; set; }

        [XmlElement(ElementName = "IsBuiltUpShowButtonVisible")]
        public bool IsBuiltUpShowButtonVisible { get; set; }

        [XmlElement(ElementName = "SectionDesignation")]
        public string? SectionDesignation { get; set; }

        [XmlElement(ElementName = "IsMemberSelectorEnabled")]
        public bool IsMemberSelectorEnabled { get; set; }
    }

    [XmlRoot(ElementName = "LoadInput")]
    public class LoadInput {

        [XmlElement(ElementName = "SelectedStrengthCheckMultiplier")]
        public double SelectedStrengthCheckMultiplier { get; set; } = 1d;

        [XmlElement(ElementName = "SelectedSeismicIncreaseFactor")]
        public double SelectedSeismicIncreaseFactor { get; set; } = 1d;

        [XmlElement(ElementName = "VWind")]
        public double VWind { get; set; } = 1000d;

        [XmlElement(ElementName = "VSeismic")]
        public double VSeismic { get; set; } = 0d;

        [XmlElement(ElementName = "SelectedCodeReference")]
        public string? SelectedCodeReference { get; set; } = "IBC 2012";
    }

    [XmlRoot(ElementName = "StrapInput")]
    public class StrapInput {

        [XmlElement(ElementName = "SelectedSide")]
        public int SelectedSide { get; set; }

        [XmlElement(ElementName = "SelectedFy")]
        public string? SelectedFy { get; set; }

        [XmlElement(ElementName = "SelectedWidth")]
        public string? SelectedWidth { get; set; }

        [XmlElement(ElementName = "SelectedDesignThickness")]
        public string? SelectedDesignThickness { get; set; }

        [XmlElement(ElementName = "SelectedFu")]
        public string? SelectedFu { get; set; }

        [XmlElement(ElementName = "SelectedNetWidth")]
        public string? SelectedNetWidth { get; set; }
    }

    [XmlRoot(ElementName = "ChordInput")]
    public class ChordInput {

        [XmlElement(ElementName = "AdditionalAxialLoads")]
        public int AdditionalAxialLoads { get; set; }

        [XmlElement(ElementName = "AdditionalMoment")]
        public int AdditionalMoment { get; set; }

        [XmlElement(ElementName = "ShowChordStrength")]
        public bool ShowChordStrength { get; set; }

        [XmlElement(ElementName = "SelectedAxialBracing")]
        public string? SelectedAxialBracing { get; set; }

        [XmlElement(ElementName = "SelectedFlexuralBracing")]
        public string? SelectedFlexuralBracing { get; set; }

        [XmlElement(ElementName = "KPhi")]
        public int KPhi { get; set; }

        [XmlElement(ElementName = "SelectedLm")]
        public string? SelectedLm { get; set; }
    }

    [XmlRoot(ElementName = "TopStrapConnection")]
    public class TopStrapConnection {

        [XmlElement(ElementName = "SelectedConnectionCapacity")]
        public int SelectedConnectionCapacity { get; set; }

        [XmlElement(ElementName = "SelectedConnectionCapacityUnits")]
        public string? SelectedConnectionCapacityUnits { get; set; }

        [XmlElement(ElementName = "PureTension")]
        public bool PureTension { get; set; }

        [XmlElement(ElementName = "VericalandHorizontal")]
        public bool VericalandHorizontal { get; set; }
    }

    [XmlRoot(ElementName = "BottomStrapConnection")]
    public class BottomStrapConnection {

        [XmlElement(ElementName = "SelectedConnectionCapacity")]
        public int SelectedConnectionCapacity { get; set; }

        [XmlElement(ElementName = "SelectedConnectionCapacityUnits")]
        public string? SelectedConnectionCapacityUnits { get; set; }

        [XmlElement(ElementName = "PureTension")]
        public bool PureTension { get; set; }

        [XmlElement(ElementName = "VericalandHorizontal")]
        public bool VericalandHorizontal { get; set; }
    }

    [XmlRoot(ElementName = "TopConnection")]
    public class TopConnection {

        [XmlElement(ElementName = "AT")]
        public int AT { get; set; }

        [XmlElement(ElementName = "PTorVHTop")]
        public string? PTorVHTop { get; set; }

        [XmlElement(ElementName = "ConnTypeTop")]
        public string? ConnTypeTop { get; set; }

        [XmlElement(ElementName = "VaTopText")]
        public string? VaTopText { get; set; }

        [XmlElement(ElementName = "VaTop")]
        public int VaTop { get; set; }
    }

    [XmlRoot(ElementName = "BottomConnection")]
    public class BottomConnection {

        [XmlElement(ElementName = "AT")]
        public int AT { get; set; }

        [XmlElement(ElementName = "PTorVHBott")]
        public string? PTorVHBott { get; set; }

        [XmlElement(ElementName = "ConnTypeBott")]
        public string? ConnTypeBott { get; set; }

        [XmlElement(ElementName = "VaBott")]
        public int VaBott { get; set; }

        [XmlElement(ElementName = "VaBottText")]
        public string? VaBottText { get; set; }
    }

    [XmlRoot(ElementName = "StrapConnectionInput")]
    public class StrapConnectionInput {

        [XmlElement(ElementName = "TopStrapConnection")]
        public TopStrapConnection? TopStrapConnection { get; set; }

        [XmlElement(ElementName = "BottomStrapConnection")]
        public BottomStrapConnection? BottomStrapConnection { get; set; }

        [XmlElement(ElementName = "TopConnection")]
        public TopConnection? TopConnection { get; set; }

        [XmlElement(ElementName = "BottomConnection")]
        public BottomConnection? BottomConnection { get; set; }
    }

    [XmlRoot(ElementName = "SPLGBeamer")]
    public class SPLGBeamer {

        [XmlElement(ElementName = "LengthConversion")]
        public int LengthConversion { get; set; }

        [XmlElement(ElementName = "SpanConversion")]
        public int SpanConversion { get; set; }

        [XmlElement(ElementName = "UniformLoadConversion")]
        public int UniformLoadConversion { get; set; }

        [XmlElement(ElementName = "StressConversion")]
        public int StressConversion { get; set; }

        [XmlElement(ElementName = "MomentConversion")]
        public int MomentConversion { get; set; }

        [XmlElement(ElementName = "MomentConversion2")]
        public int MomentConversion2 { get; set; }

        [XmlElement(ElementName = "ForceConversion")]
        public int ForceConversion { get; set; }

        [XmlElement(ElementName = "PressureConversion")]
        public int PressureConversion { get; set; }

        [XmlElement(ElementName = "BigUniformLoadConversion")]
        public int BigUniformLoadConversion { get; set; }

        [XmlElement(ElementName = "UnifTorsionConversion")]
        public int UnifTorsionConversion { get; set; }

        [XmlElement(ElementName = "TorqueConversion")]
        public int TorqueConversion { get; set; }

        [XmlElement(ElementName = "IsLoaded")]
        public bool IsLoaded { get; set; }

        [XmlElement(ElementName = "IsPunched")]
        public bool IsPunched { get; set; }

        [XmlElement(ElementName = "IsSpanChangeComplete")]
        public bool IsSpanChangeComplete { get; set; }

        [XmlElement(ElementName = "IsTopOverhangChangeComplete")]
        public bool IsTopOverhangChangeComplete { get; set; }

        [XmlElement(ElementName = "IsBottomOverhangChangeComplete")]
        public bool IsBottomOverhangChangeComplete { get; set; }

        [XmlElement(ElementName = "WWOInterconnectionSpacingUnit")]
        public string? WWOInterconnectionSpacingUnit { get; set; }

        [XmlElement(ElementName = "LengthUnit")]
        public string? LengthUnit { get; set; }

        [XmlElement(ElementName = "FcUnit")]
        public string? FcUnit { get; set; }

        [XmlElement(ElementName = "ThicknessUnit")]
        public string? ThicknessUnit { get; set; }

        [XmlElement(ElementName = "IsCustomizeName")]
        public bool IsCustomizeName { get; set; }

        [XmlElement(ElementName = "IsModalNameChanged")]
        public bool IsModalNameChanged { get; set; }

        [XmlElement(ElementName = "StressUnit")]
        public string? StressUnit { get; set; }

        [XmlElement(ElementName = "MomentUnit")]
        public string? MomentUnit { get; set; }

        [XmlElement(ElementName = "MomentUnit2")]
        public string? MomentUnit2 { get; set; }

        [XmlElement(ElementName = "UniformLoadUnit")]
        public string? UniformLoadUnit { get; set; }

        [XmlElement(ElementName = "UniformLoadBeamUnit")]
        public string? UniformLoadBeamUnit { get; set; }

        [XmlElement(ElementName = "UniformLoadBeamImageUnit")]
        public string? UniformLoadBeamImageUnit { get; set; }

        [XmlElement(ElementName = "ForceUnit")]
        public string? ForceUnit { get; set; }

        [XmlElement(ElementName = "BigForceUnit")]
        public string? BigForceUnit { get; set; }

        [XmlElement(ElementName = "PressureUnit")]
        public string? PressureUnit { get; set; }

        [XmlElement(ElementName = "WallConnectionpPressureUnit")]
        public string? WallConnectionpPressureUnit { get; set; }

        [XmlElement(ElementName = "SelectedIndex")]
        public int SelectedIndex { get; set; }

        [XmlElement(ElementName = "SpanUnit")]
        public string? SpanUnit { get; set; }

        [XmlElement(ElementName = "KPhiUnit")]
        public string? KPhiUnit { get; set; }

        [XmlElement(ElementName = "TriAreaUnit")]
        public string? TriAreaUnit { get; set; }

        [XmlElement(ElementName = "UnifTorsionUnit")]
        public string? UnifTorsionUnit { get; set; }

        [XmlElement(ElementName = "ConcTorqueUnit")]
        public string? ConcTorqueUnit { get; set; }

        [XmlElement(ElementName = "TensionUnit")]
        public string? TensionUnit { get; set; }

        [XmlElement(ElementName = "LengthContentUnit")]
        public string? LengthContentUnit { get; set; }

        [XmlElement(ElementName = "HeightContentUnit")]
        public string? HeightContentUnit { get; set; }

        [XmlElement(ElementName = "VContentUnit")]
        public string? VContentUnit { get; set; }

        [XmlElement(ElementName = "IsEnable")]
        public bool IsEnable { get; set; }

        [XmlElement(ElementName = "IsCalculationNeed")]
        public bool IsCalculationNeed { get; set; }

        [XmlElement(ElementName = "SkipCalculations")]
        public bool SkipCalculations { get; set; }

        [XmlElement(ElementName = "HasError")]
        public string? HasError { get; set; }

        [XmlElement(ElementName = "SelectedLgBeamerConfiguration")]
        public string? SelectedLgBeamerConfiguration { get; set; }

        [XmlElement(ElementName = "SelectedSectionType")]
        public string? SelectedSectionType { get; set; }

        [XmlElement(ElementName = "SelectedInterConnectionSpacing")]
        public int SelectedInterConnectionSpacing { get; set; }

        [XmlElement(ElementName = "SelectedSheathingParameter")]
        public string? SelectedSheathingParameter { get; set; }

        [XmlElement(ElementName = "ConnectionLoadModifier")]
        public int ConnectionLoadModifier { get; set; }

        [XmlElement(ElementName = "WallDeadLoadIB6")]
        public double WallDeadLoadIB6 { get; set; }

        [XmlElement(ElementName = "IncludedConnectorOutput_cv")]
        public bool IncludedConnectorOutputCv { get; set; }

        [XmlElement(ElementName = "IncludedRosConnectorOutput_cv")]
        public bool IncludedRosConnectorOutputCv { get; set; }

        [XmlElement(ElementName = "ReturnToButtonControlClick")]
        public string? ReturnToButtonControlClick { get; set; }

        [XmlElement(ElementName = "Strength")]
        public string? Strength { get; set; }

        [XmlElement(ElementName = "Deflection")]
        public string? Deflection { get; set; }
    }

    [XmlRoot(ElementName = "ListItem")]
    public class ListItem {

        [XmlElement(ElementName = "Name")]
        public string? Name { get; set; }

        [XmlElement(ElementName = "Value")]
        public int Value { get; set; }

        [XmlElement(ElementName = "Unit")]
        public object? Unit { get; set; }
    }

    [XmlRoot(ElementName = "HDNameList")]
    public class HDNameList {

        [XmlElement(ElementName = "ListItem")]
        public List<ListItem>? ListItem { get; set; }
    }

    [XmlRoot(ElementName = "HoldDownandTie")]
    public class HoldDownandTie {

        [XmlAttribute(AttributeName = "SortOrder")]
        public int SortOrder { get; set; }

        [XmlAttribute(AttributeName = "Chordmils")]
        public string? Chordmils { get; set; }

        [XmlAttribute(AttributeName = "PhiTn")]
        public int PhiTn { get; set; }

        [XmlAttribute(AttributeName = "DeflatPhiTn")]
        public double DeflatPhiTn { get; set; }

        [XmlAttribute(AttributeName = "DeflatAsd")]
        public string? DeflatAsd { get; set; }

        [XmlAttribute(AttributeName = "Ta")]
        public int Ta { get; set; }

        [XmlAttribute(AttributeName = "Heighth0")]
        public string? Heighth0 { get; set; }

        [XmlAttribute(AttributeName = "RodDiameter")]
        public double RodDiameter { get; set; }
    }

    [XmlRoot(ElementName = "StackedXBracesDataHoldDownandTieData")]
    public class StackedXBracesDataHoldDownandTieData {

        [XmlElement(ElementName = "HoldDownandTie")]
        public List<HoldDownandTie>? HoldDownandTie { get; set; }

        [XmlAttribute(AttributeName = "type")]
        public string? Type { get; set; }
    }

    [XmlRoot(ElementName = "SimpleShearwallDataHoldDownandTieData")]
    public class SimpleShearwallDataHoldDownandTieData {

        [XmlElement(ElementName = "StackedXBracesDataHoldDownandTieData")]
        public List<StackedXBracesDataHoldDownandTieData>? StackedXBracesDataHoldDownandTieData { get; set; }
    }

    [XmlRoot(ElementName = "LrodItemSource")]
    public class LrodItemSource {

        [XmlElement(ElementName = "ListItem")]
        public List<ListItem>? ListItem { get; set; }
    }

    [XmlRoot(ElementName = "XBraceViewModel")]
    public record XBraceViewModel {

        [XmlElement(ElementName = "ModelName")]
        public string? ModelName { get; set; }

        [XmlElement(ElementName = "LengthConversion")]
        public int LengthConversion { get; set; }

        [XmlElement(ElementName = "SpanConversion")]
        public int SpanConversion { get; set; }

        [XmlElement(ElementName = "UniformLoadConversion")]
        public int UniformLoadConversion { get; set; }

        [XmlElement(ElementName = "StressConversion")]
        public int StressConversion { get; set; }

        [XmlElement(ElementName = "MomentConversion")]
        public int MomentConversion { get; set; }

        [XmlElement(ElementName = "MomentConversion2")]
        public int MomentConversion2 { get; set; }

        [XmlElement(ElementName = "ForceConversion")]
        public int ForceConversion { get; set; }

        [XmlElement(ElementName = "PressureConversion")]
        public int PressureConversion { get; set; }

        [XmlElement(ElementName = "BigUniformLoadConversion")]
        public int BigUniformLoadConversion { get; set; }

        [XmlElement(ElementName = "UnifTorsionConversion")]
        public int UnifTorsionConversion { get; set; }

        [XmlElement(ElementName = "TorqueConversion")]
        public int TorqueConversion { get; set; }

        [XmlElement(ElementName = "IsLoaded")]
        public bool IsLoaded { get; set; }

        [XmlElement(ElementName = "IsPunched")]
        public bool IsPunched { get; set; }

        [XmlElement(ElementName = "IsSpanChangeComplete")]
        public bool IsSpanChangeComplete { get; set; }

        [XmlElement(ElementName = "IsTopOverhangChangeComplete")]
        public bool IsTopOverhangChangeComplete { get; set; }

        [XmlElement(ElementName = "IsBottomOverhangChangeComplete")]
        public bool IsBottomOverhangChangeComplete { get; set; }

        [XmlElement(ElementName = "WWOInterconnectionSpacingUnit")]
        public string? WWOInterconnectionSpacingUnit { get; set; }

        [XmlElement(ElementName = "LengthUnit")]
        public string? LengthUnit { get; set; }

        [XmlElement(ElementName = "FcUnit")]
        public string? FcUnit { get; set; }

        [XmlElement(ElementName = "ThicknessUnit")]
        public string? ThicknessUnit { get; set; }

        [XmlElement(ElementName = "Name")]
        public string? Name { get; set; }

        [XmlElement(ElementName = "MaskedModelName")]
        public string? MaskedModelName { get; set; }

        [XmlElement(ElementName = "IsCustomizeName")]
        public bool IsCustomizeName { get; set; }

        [XmlElement(ElementName = "IsModalNameChanged")]
        public bool IsModalNameChanged { get; set; }

        [XmlElement(ElementName = "StressUnit")]
        public string? StressUnit { get; set; }

        [XmlElement(ElementName = "MomentUnit")]
        public string? MomentUnit { get; set; }

        [XmlElement(ElementName = "MomentUnit2")]
        public string? MomentUnit2 { get; set; }

        [XmlElement(ElementName = "UniformLoadUnit")]
        public string? UniformLoadUnit { get; set; }

        [XmlElement(ElementName = "UniformLoadBeamUnit")]
        public string? UniformLoadBeamUnit { get; set; }

        [XmlElement(ElementName = "UniformLoadBeamImageUnit")]
        public string? UniformLoadBeamImageUnit { get; set; }

        [XmlElement(ElementName = "ForceUnit")]
        public string? ForceUnit { get; set; }

        [XmlElement(ElementName = "BigForceUnit")]
        public string? BigForceUnit { get; set; }

        [XmlElement(ElementName = "PressureUnit")]
        public string? PressureUnit { get; set; }

        [XmlElement(ElementName = "WallConnectionpPressureUnit")]
        public string? WallConnectionpPressureUnit { get; set; }

        [XmlElement(ElementName = "SelectedIndex")]
        public int SelectedIndex { get; set; }

        [XmlElement(ElementName = "SpanUnit")]
        public string? SpanUnit { get; set; }

        [XmlElement(ElementName = "KPhiUnit")]
        public string? KPhiUnit { get; set; }

        [XmlElement(ElementName = "TriAreaUnit")]
        public string? TriAreaUnit { get; set; }

        [XmlElement(ElementName = "UnifTorsionUnit")]
        public string? UnifTorsionUnit { get; set; }

        [XmlElement(ElementName = "ConcTorqueUnit")]
        public string? ConcTorqueUnit { get; set; }

        [XmlElement(ElementName = "TensionUnit")]
        public string? TensionUnit { get; set; }

        [XmlElement(ElementName = "LengthContentUnit")]
        public string? LengthContentUnit { get; set; }

        [XmlElement(ElementName = "HeightContentUnit")]
        public string? HeightContentUnit { get; set; }

        [XmlElement(ElementName = "VContentUnit")]
        public string? VContentUnit { get; set; }

        [XmlElement(ElementName = "IsEnable")]
        public bool IsEnable { get; set; }

        [XmlElement(ElementName = "IsCalculationNeed")]
        public bool IsCalculationNeed { get; set; }

        [XmlElement(ElementName = "SkipCalculations")]
        public bool SkipCalculations { get; set; }

        [XmlElement(ElementName = "HasError")]
        public string? HasError { get; set; }

        [XmlElement(ElementName = "SelectedLgBeamerConfiguration")]
        public string? SelectedLgBeamerConfiguration { get; set; }

        [XmlElement(ElementName = "SelectedSectionType")]
        public string? SelectedSectionType { get; set; }

        [XmlElement(ElementName = "SelectedInterConnectionSpacing")]
        public int SelectedInterConnectionSpacing { get; set; }

        [XmlElement(ElementName = "SelectedSheathingParameter")]
        public string? SelectedSheathingParameter { get; set; }

        [XmlElement(ElementName = "ConnectionLoadModifier")]
        public int ConnectionLoadModifier { get; set; }

        [XmlElement(ElementName = "WallDeadLoadIB6")]
        public double WallDeadLoadIB6 { get; set; }

        [XmlElement(ElementName = "IncludedConnectorOutput_cv")]
        public bool IncludedConnectorOutputCv { get; set; }

        [XmlElement(ElementName = "IncludedRosConnectorOutput_cv")]
        public bool IncludedRosConnectorOutputCv { get; set; }

        [XmlElement(ElementName = "InputMode")]
        public string? InputMode { get; set; }

        [XmlElement(ElementName = "LoadInput")]
        public LoadInput? LoadInput { get; set; }

        [XmlElement(ElementName = "StrapInput")]
        public StrapInput? StrapInput { get; set; }

        [XmlElement(ElementName = "ChordInput")]
        public ChordInput? ChordInput { get; set; }

        [XmlElement(ElementName = "StrapConnectionInput")]
        public StrapConnectionInput? StrapConnectionInput { get; set; }

        [XmlElement(ElementName = "SPLGBeamer")]
        public SPLGBeamer? SPLGBeamer { get; set; }

        [XmlElement(ElementName = "FyContentUnit")]
        public string? FyContentUnit { get; set; }

        [XmlElement(ElementName = "WidthContentUnit")]
        public string? WidthContentUnit { get; set; }

        [XmlElement(ElementName = "DesignThicknessContentUnit")]
        public string? DesignThicknessContentUnit { get; set; }

        [XmlElement(ElementName = "FuContentUnit")]
        public string? FuContentUnit { get; set; }

        [XmlElement(ElementName = "HDNameList")]
        public HDNameList? HDNameList { get; set; }

        [XmlElement(ElementName = "SimpleShearwallDataHoldDownandTieData")]
        public SimpleShearwallDataHoldDownandTieData? SimpleShearwallDataHoldDownandTieData { get; set; }

        [XmlElement(ElementName = "LrodItemSource")]
        public LrodItemSource? LrodItemSource { get; set; }

        [XmlElement(ElementName = "SelectedHDName")]
        public string? SelectedHDName { get; set; }

        [XmlElement(ElementName = "PhiTn")]
        public int PhiTn { get; set; }

        [XmlElement(ElementName = "DeflatPhiTn")]
        public double DeflatPhiTn { get; set; }

        [XmlElement(ElementName = "Ta")]
        public int Ta { get; set; }

        [XmlElement(ElementName = "Height0")]
        public string? Height0 { get; set; }

        [XmlElement(ElementName = "RodDiameter")]
        public double RodDiameter { get; set; }

        [XmlElement(ElementName = "Dv")]
        public double Dv { get; set; }

        [XmlElement(ElementName = "DvAsd")]
        public double DvAsd { get; set; }

        [XmlElement(ElementName = "RodArea")]
        public double RodArea { get; set; }

        [XmlElement(ElementName = "SelectedLrodText")]
        public string? SelectedLrodText { get; set; }

        [XmlElement(ElementName = "SelectedLrod")]
        public int SelectedLrod { get; set; }

        [XmlElement(ElementName = "Length")]
        public double Length { get; set; }

        [XmlElement(ElementName = "Height")]
        public double Height { get; set; }
    }

    [XmlType("XBraceWs")]
    public record XBraceWs : BaseWorkSpaceModel { }

    [XmlInclude(typeof(XBraceWs))]
    [XmlRoot(ElementName = "BaseWorkSpaceModel")]
    public record BaseWorkSpaceModel {

        [XmlElement(ElementName = "WSDisplayTitle")]
        public string? WSDisplayTitle { get; set; }

        [XmlElement(ElementName = "WSModelName")]
        public string? WSModelName { get; set; }

        [XmlElement(ElementName = "IsAlphabeticalOrder")]
        public bool IsAlphabeticalOrder { get; set; }

        [XmlElement(ElementName = "IsEnteredOrder")]
        public bool IsEnteredOrder { get; set; }

        [XmlElement(ElementName = "IsCollapsedModelName")]
        public bool IsCollapsedModelName { get; set; }

        [XmlElement(ElementName = "IsIncludeForPrint")]
        public bool IsIncludeForPrint { get; set; }

        [XmlElement(ElementName = "beamViewModel")]
        public BeamViewModel? BeamViewModel { get; set; }

        [XmlElement(ElementName = "CommonViewModel")]
        public CommonViewModel? CommonViewModel { get; set; }

        [XmlElement(ElementName = "XBraceViewModel")]
        public XBraceViewModel? XBraceViewModel { get; set; }

        [XmlAttribute(AttributeName = "type")]
        public string? Type { get; set; }

        [XmlText]
        public string? Text { get; set; }
    }

    [XmlRoot(ElementName = "SelectedConnector_R1")]
    public class SelectedConnectorR1 {

        [XmlElement(ElementName = "canPxUpdate")]
        public bool CanPxUpdate { get; set; }

        [XmlElement(ElementName = "Title")]
        public string? Title { get; set; }

        [XmlElement(ElementName = "HasChildren")]
        public bool HasChildren { get; set; }

        [XmlElement(ElementName = "IsSelectable")]
        public bool IsSelectable { get; set; }

        [XmlElement(ElementName = "RootModel")]
        public string? RootModel { get; set; }

        [XmlElement(ElementName = "ModelType")]
        public string? ModelType { get; set; }

        [XmlElement(ElementName = "ModelID")]
        public string? ModelID { get; set; }

        [XmlElement(ElementName = "NoOfScrews")]
        public int NoOfScrews { get; set; }

        [XmlElement(ElementName = "F2")]
        public int F2 { get; set; }

        [XmlElement(ElementName = "F3")]
        public int F3 { get; set; }

        [XmlElement(ElementName = "F2F3_ASD")]
        public int F2F3ASD { get; set; }

        [XmlElement(ElementName = "F2F3_LRFD")]
        public int F2F3LRFD { get; set; }

        [XmlElement(ElementName = "F2F3_ServiceLimit")]
        public int F2F3ServiceLimit { get; set; }

        [XmlElement(ElementName = "F4")]
        public int F4 { get; set; }

        [XmlElement(ElementName = "StressIndex")]
        public double StressIndex { get; set; }

        [XmlElement(ElementName = "Gauge")]
        public string? Gauge { get; set; }

        [XmlElement(ElementName = "AllowableLoad_BaseTrack")]
        public int AllowableLoadBaseTrack { get; set; }

        [XmlElement(ElementName = "AllowableLoad_SlipTrack")]
        public int AllowableLoadSlipTrack { get; set; }

        [XmlElement(ElementName = "ksi_SlipTrack")]
        public int KsiSlipTrack { get; set; }

        [XmlElement(ElementName = "AllowableLoad_SlottedTrack")]
        public int AllowableLoadSlottedTrack { get; set; }

        [XmlElement(ElementName = "ksi_SlottedTrack")]
        public int KsiSlottedTrack { get; set; }

        [XmlElement(ElementName = "ConnectorType")]
        public string? ConnectorType { get; set; }

        [XmlElement(ElementName = "IsByOthers")]
        public bool IsByOthers { get; set; }

        [XmlElement(ElementName = "NoOfConnectors")]
        public int NoOfConnectors { get; set; }

        [XmlElement(ElementName = "P")]
        public int P { get; set; }

        [XmlElement(ElementName = "Px")]
        public int Px { get; set; }

        [XmlElement(ElementName = "Py")]
        public int Py { get; set; }

        [XmlElement(ElementName = "IsConnectorSelected")]
        public bool IsConnectorSelected { get; set; }

        [XmlElement(ElementName = "F2_F3_Applied")]
        public int F2F3Applied { get; set; }

        [XmlElement(ElementName = "F4_Applied")]
        public int F4Applied { get; set; }

        [XmlElement(ElementName = "IsExpanded")]
        public bool IsExpanded { get; set; }

        [XmlElement(ElementName = "IsSelected")]
        public bool IsSelected { get; set; }
    }

    [XmlRoot(ElementName = "SelectedConnector_R2")]
    public class SelectedConnectorR2 {

        [XmlElement(ElementName = "canPxUpdate")]
        public bool CanPxUpdate { get; set; }

        [XmlElement(ElementName = "Title")]
        public string? Title { get; set; }

        [XmlElement(ElementName = "HasChildren")]
        public bool HasChildren { get; set; }

        [XmlElement(ElementName = "IsSelectable")]
        public bool IsSelectable { get; set; }

        [XmlElement(ElementName = "RootModel")]
        public string? RootModel { get; set; }

        [XmlElement(ElementName = "ModelType")]
        public string? ModelType { get; set; }

        [XmlElement(ElementName = "ModelID")]
        public string? ModelID { get; set; }

        [XmlElement(ElementName = "NoOfScrews")]
        public int NoOfScrews { get; set; }

        [XmlElement(ElementName = "F2")]
        public int F2 { get; set; }

        [XmlElement(ElementName = "F3")]
        public int F3 { get; set; }

        [XmlElement(ElementName = "F2F3_ASD")]
        public int F2F3ASD { get; set; }

        [XmlElement(ElementName = "F2F3_LRFD")]
        public int F2F3LRFD { get; set; }

        [XmlElement(ElementName = "F2F3_ServiceLimit")]
        public int F2F3ServiceLimit { get; set; }

        [XmlElement(ElementName = "F4")]
        public int F4 { get; set; }

        [XmlElement(ElementName = "StressIndex")]
        public double StressIndex { get; set; }

        [XmlElement(ElementName = "Gauge")]
        public string? Gauge { get; set; }

        [XmlElement(ElementName = "AllowableLoad_BaseTrack")]
        public int AllowableLoadBaseTrack { get; set; }

        [XmlElement(ElementName = "AllowableLoad_SlipTrack")]
        public int AllowableLoadSlipTrack { get; set; }

        [XmlElement(ElementName = "ksi_SlipTrack")]
        public int KsiSlipTrack { get; set; }

        [XmlElement(ElementName = "AllowableLoad_SlottedTrack")]
        public int AllowableLoadSlottedTrack { get; set; }

        [XmlElement(ElementName = "ksi_SlottedTrack")]
        public int KsiSlottedTrack { get; set; }

        [XmlElement(ElementName = "ConnectorType")]
        public string? ConnectorType { get; set; }

        [XmlElement(ElementName = "IsByOthers")]
        public bool IsByOthers { get; set; }

        [XmlElement(ElementName = "NoOfConnectors")]
        public int NoOfConnectors { get; set; }

        [XmlElement(ElementName = "P")]
        public int P { get; set; }

        [XmlElement(ElementName = "Px")]
        public int Px { get; set; }

        [XmlElement(ElementName = "Py")]
        public int Py { get; set; }

        [XmlElement(ElementName = "IsConnectorSelected")]
        public bool IsConnectorSelected { get; set; }

        [XmlElement(ElementName = "F2_F3_Applied")]
        public int F2F3Applied { get; set; }

        [XmlElement(ElementName = "F4_Applied")]
        public int F4Applied { get; set; }

        [XmlElement(ElementName = "IsExpanded")]
        public bool IsExpanded { get; set; }

        [XmlElement(ElementName = "IsSelected")]
        public bool IsSelected { get; set; }
    }

    [XmlRoot(ElementName = "SelectedConnector_R3")]
    public class SelectedConnectorR3 {

        [XmlElement(ElementName = "canPxUpdate")]
        public bool CanPxUpdate { get; set; }

        [XmlElement(ElementName = "Title")]
        public string? Title { get; set; }

        [XmlElement(ElementName = "HasChildren")]
        public bool HasChildren { get; set; }

        [XmlElement(ElementName = "IsSelectable")]
        public bool IsSelectable { get; set; }

        [XmlElement(ElementName = "RootModel")]
        public string? RootModel { get; set; }

        [XmlElement(ElementName = "ModelType")]
        public string? ModelType { get; set; }

        [XmlElement(ElementName = "ModelID")]
        public string? ModelID { get; set; }

        [XmlElement(ElementName = "NoOfScrews")]
        public int NoOfScrews { get; set; }

        [XmlElement(ElementName = "F2")]
        public int F2 { get; set; }

        [XmlElement(ElementName = "F3")]
        public int F3 { get; set; }

        [XmlElement(ElementName = "F2F3_ASD")]
        public int F2F3ASD { get; set; }

        [XmlElement(ElementName = "F2F3_LRFD")]
        public int F2F3LRFD { get; set; }

        [XmlElement(ElementName = "F2F3_ServiceLimit")]
        public int F2F3ServiceLimit { get; set; }

        [XmlElement(ElementName = "F4")]
        public int F4 { get; set; }

        [XmlElement(ElementName = "StressIndex")]
        public int StressIndex { get; set; }

        [XmlElement(ElementName = "Gauge")]
        public string? Gauge { get; set; }

        [XmlElement(ElementName = "AllowableLoad_BaseTrack")]
        public int AllowableLoadBaseTrack { get; set; }

        [XmlElement(ElementName = "AllowableLoad_SlipTrack")]
        public int AllowableLoadSlipTrack { get; set; }

        [XmlElement(ElementName = "ksi_SlipTrack")]
        public int KsiSlipTrack { get; set; }

        [XmlElement(ElementName = "AllowableLoad_SlottedTrack")]
        public int AllowableLoadSlottedTrack { get; set; }

        [XmlElement(ElementName = "ksi_SlottedTrack")]
        public int KsiSlottedTrack { get; set; }

        [XmlElement(ElementName = "ConnectorType")]
        public string? ConnectorType { get; set; }

        [XmlElement(ElementName = "IsByOthers")]
        public bool IsByOthers { get; set; }

        [XmlElement(ElementName = "NoOfConnectors")]
        public int NoOfConnectors { get; set; }

        [XmlElement(ElementName = "P")]
        public int P { get; set; }

        [XmlElement(ElementName = "Px")]
        public int Px { get; set; }

        [XmlElement(ElementName = "Py")]
        public int Py { get; set; }

        [XmlElement(ElementName = "IsConnectorSelected")]
        public bool IsConnectorSelected { get; set; }

        [XmlElement(ElementName = "F2_F3_Applied")]
        public int F2F3Applied { get; set; }

        [XmlElement(ElementName = "F4_Applied")]
        public int F4Applied { get; set; }

        [XmlElement(ElementName = "IsExpanded")]
        public bool IsExpanded { get; set; }

        [XmlElement(ElementName = "IsSelected")]
        public bool IsSelected { get; set; }
    }

    [XmlRoot(ElementName = "SelectedConnector_R4")]
    public class SelectedConnectorR4 {

        [XmlElement(ElementName = "canPxUpdate")]
        public bool CanPxUpdate { get; set; }

        [XmlElement(ElementName = "Title")]
        public string? Title { get; set; }

        [XmlElement(ElementName = "HasChildren")]
        public bool HasChildren { get; set; }

        [XmlElement(ElementName = "IsSelectable")]
        public bool IsSelectable { get; set; }

        [XmlElement(ElementName = "RootModel")]
        public string? RootModel { get; set; }

        [XmlElement(ElementName = "ModelType")]
        public string? ModelType { get; set; }

        [XmlElement(ElementName = "ModelID")]
        public string? ModelID { get; set; }

        [XmlElement(ElementName = "NoOfScrews")]
        public int NoOfScrews { get; set; }

        [XmlElement(ElementName = "F2")]
        public int F2 { get; set; }

        [XmlElement(ElementName = "F3")]
        public int F3 { get; set; }

        [XmlElement(ElementName = "F2F3_ASD")]
        public int F2F3ASD { get; set; }

        [XmlElement(ElementName = "F2F3_LRFD")]
        public int F2F3LRFD { get; set; }

        [XmlElement(ElementName = "F2F3_ServiceLimit")]
        public int F2F3ServiceLimit { get; set; }

        [XmlElement(ElementName = "F4")]
        public int F4 { get; set; }

        [XmlElement(ElementName = "StressIndex")]
        public int StressIndex { get; set; }

        [XmlElement(ElementName = "Gauge")]
        public string? Gauge { get; set; }

        [XmlElement(ElementName = "AllowableLoad_BaseTrack")]
        public int AllowableLoadBaseTrack { get; set; }

        [XmlElement(ElementName = "AllowableLoad_SlipTrack")]
        public int AllowableLoadSlipTrack { get; set; }

        [XmlElement(ElementName = "ksi_SlipTrack")]
        public int KsiSlipTrack { get; set; }

        [XmlElement(ElementName = "AllowableLoad_SlottedTrack")]
        public int AllowableLoadSlottedTrack { get; set; }

        [XmlElement(ElementName = "ksi_SlottedTrack")]
        public int KsiSlottedTrack { get; set; }

        [XmlElement(ElementName = "ConnectorType")]
        public string? ConnectorType { get; set; }

        [XmlElement(ElementName = "IsByOthers")]
        public bool IsByOthers { get; set; }

        [XmlElement(ElementName = "NoOfConnectors")]
        public int NoOfConnectors { get; set; }

        [XmlElement(ElementName = "P")]
        public int P { get; set; }

        [XmlElement(ElementName = "Px")]
        public int Px { get; set; }

        [XmlElement(ElementName = "Py")]
        public int Py { get; set; }

        [XmlElement(ElementName = "IsConnectorSelected")]
        public bool IsConnectorSelected { get; set; }

        [XmlElement(ElementName = "F2_F3_Applied")]
        public int F2F3Applied { get; set; }

        [XmlElement(ElementName = "F4_Applied")]
        public int F4Applied { get; set; }

        [XmlElement(ElementName = "IsExpanded")]
        public bool IsExpanded { get; set; }

        [XmlElement(ElementName = "IsSelected")]
        public bool IsSelected { get; set; }
    }

    [XmlRoot(ElementName = "SelectedBeamConnectors")]
    public class SelectedBeamConnectors {

        [XmlElement(ElementName = "SelectedConnector_R1")]
        public SelectedConnectorR1? SelectedConnectorR1 { get; set; }

        [XmlElement(ElementName = "SelectedConnector_R2")]
        public SelectedConnectorR2? SelectedConnectorR2 { get; set; }

        [XmlElement(ElementName = "SelectedConnector_R3")]
        public SelectedConnectorR3? SelectedConnectorR3 { get; set; }

        [XmlElement(ElementName = "SelectedConnector_R4")]
        public SelectedConnectorR4? SelectedConnectorR4 { get; set; }
    }

    [XmlRoot(ElementName = "XBraceViewModels")]
    public class XBraceViewModels {

        [XmlElement(ElementName = "BaseWorkSpaceModel")]
        public List<BaseWorkSpaceModel>? BaseWorkSpaceModel { get; set; }
    }

    [XmlRoot(ElementName = "WorkspaceViewModel")]
    public class WorkspaceViewModel {

        [XmlElement(ElementName = "CustomWorkspace")]
        public object? CustomWorkspace { get; set; }

        [XmlElement(ElementName = "BeamViewModels")]
        public object? BeamViewModels { get; set; }

        [XmlElement(ElementName = "GeneralInteractionsViewModels")]
        public object? GeneralInteractionsViewModels { get; set; }

        [XmlElement(ElementName = "XBraceViewModels")]
        public XBraceViewModels? XBraceViewModels { get; set; }

        [XmlElement(ElementName = "RoofRafterViewModels")]
        public object? RoofRafterViewModels { get; set; }

        [XmlElement(ElementName = "ShearWallViewModels")]
        public object? ShearWallViewModels { get; set; }

        [XmlElement(ElementName = "WallViewModels")]
        public object? WallViewModels { get; set; }

        [XmlElement(ElementName = "Wall2SpanViewModels")]
        public object? Wall2SpanViewModels { get; set; }

        [XmlElement(ElementName = "SpandrelViewModels")]
        public object? SpandrelViewModels { get; set; }

        [XmlElement(ElementName = "FloorViewModels")]
        public object? FloorViewModels { get; set; }

        [XmlElement(ElementName = "StackWallsViewModels")]
        public object? StackWallsViewModels { get; set; }

        [XmlElement(ElementName = "StackedXBracesViewModels")]
        public object? StackedXBracesViewModels { get; set; }

        [XmlElement(ElementName = "StackedShearwallsViewModels")]
        public object? StackedShearwallsViewModels { get; set; }

        [XmlElement(ElementName = "KneewallViewModels")]
        public object? KneewallViewModels { get; set; }

        [XmlElement(ElementName = "WindModuleViewModels")]
        public object? WindModuleViewModels { get; set; }

        [XmlElement(ElementName = "WallStudViewModels")]
        public object? WallStudViewModels { get; set; }

        [XmlElement(ElementName = "CeilingViewModels")]
        public object? CeilingViewModels { get; set; }

        [XmlElement(ElementName = "IsCustomWorkspaceReport")]
        public bool IsCustomWorkspaceReport { get; set; }

        [XmlAttribute(AttributeName = "xsi")]
        public string? Xsi { get; set; }

        [XmlAttribute(AttributeName = "xsd")]
        public string? Xsd { get; set; }

        [XmlText]
        public string? Text { get; set; }
    }
}

public class XBraceWs{}
