# AltiumSharp Property Coverage - Complete Inventory

Generated: 2026-09-24 21:28:15 UTC

This file lists EVERY property found in the JSON test data (Altium ground truth)
and whether it is implemented in the model/DTO classes.

Legend:
- [x] = Implemented in model AND DTO (or model-only for PCB types which have no DTO)
- [~] = Partially implemented (in DTO but not model, or vice versa)
- [ ] = NOT implemented anywhere

## Table of Contents

### PCB Types
- [Pcb:Arc](#pcbarc)
- [Pcb:Component](#pcbcomponent)
- [Pcb:ComponentBody](#pcbcomponentbody)
- [Pcb:EmbeddedBoard](#pcbembeddedboard)
- [Pcb:Fill](#pcbfill)
- [Pcb:Net](#pcbnet)
- [Pcb:Pad](#pcbpad)
- [Pcb:Polygon](#pcbpolygon)
- [Pcb:Region](#pcbregion)
- [Pcb:Text](#pcbtext)
- [Pcb:Track](#pcbtrack)
- [Pcb:Via](#pcbvia)

### Schematic Types
- [Sch:Arc](#scharc)
- [Sch:Bezier](#schbezier)
- [Sch:Blanket](#schblanket)
- [Sch:Bus](#schbus)
- [Sch:BusEntry](#schbusentry)
- [Sch:Component](#schcomponent)
- [Sch:Designator](#schdesignator)
- [Sch:Ellipse](#schellipse)
- [Sch:EllipticalArc](#schellipticalarc)
- [Sch:Image](#schimage)
- [Sch:Junction](#schjunction)
- [Sch:Label](#schlabel)
- [Sch:Line](#schline)
- [Sch:NetLabel](#schnetlabel)
- [Sch:NoERC](#schnoerc)
- [Sch:Parameter](#schparameter)
- [Sch:ParameterSet](#schparameterset)
- [Sch:Pie](#schpie)
- [Sch:Pin](#schpin)
- [Sch:Polygon](#schpolygon)
- [Sch:Polyline](#schpolyline)
- [Sch:Port](#schport)
- [Sch:PowerObject](#schpowerobject)
- [Sch:PowerPort](#schpowerport)
- [Sch:Rectangle](#schrectangle)
- [Sch:RoundRectangle](#schroundrectangle)
- [Sch:SheetEntry](#schsheetentry)
- [Sch:SheetSymbol](#schsheetsymbol)
- [Sch:TextFrame](#schtextframe)
- [Sch:Wire](#schwire)

# PCB Types

---

## Pcb:Arc (91 JSON properties, found in 23 files)

Model class: `PcbArc` (42 properties)
DTO class: *(none — binary format, no DTO)*

- [x] `allowGlobalEdit` (bool) — samples: true
- [x] `enabled` (bool) — samples: true
- [x] `endAngle` (int) — samples: 360, 90, 270
- [x] `endX` (object) — samples: {...}
- [x] `endY` (object) — samples: {...}
- [x] `isAssyTestpoint_Bottom` (bool) — samples: false
- [x] `isAssyTestpoint_Top` (bool) — samples: false
- [x] `isElectricalPrim` (bool) — samples: false, true
- [x] `isFreePrimitive` (bool) — samples: true
- [x] `isHidden` (bool) — samples: false
- [x] `isKeepout` (bool) — samples: false, true
- [x] `isPreRoute` (bool) — samples: false
- [x] `isTenting` (bool) — samples: false
- [x] `isTenting_Bottom` (bool) — samples: false
- [x] `isTenting_Top` (bool) — samples: false
- [x] `isTestpoint_Bottom` (bool) — samples: false
- [x] `isTestpoint_Top` (bool) — samples: false
- [x] `layer` (int) — samples: 33, 69, 56
- [x] `lineWidth` (object) — samples: {...}
- [x] `moveable` (bool) — samples: true
- [x] `net` (string) — samples: ""
- [x] `pasteMaskExpansion` (object) — samples: {...}
- [x] `polygonOutline` (bool) — samples: false
- [x] `powerPlaneClearance` (object) — samples: {...}
- [x] `powerPlaneConnectStyle` (int) — samples: 2, 0
- [x] `powerPlaneReliefExpansion` (object) — samples: {...}
- [x] `radius` (object) — samples: {...}
- [x] `reliefAirGap` (object) — samples: {...}
- [x] `reliefConductorWidth` (object) — samples: {...}
- [x] `reliefEntries` (int) — samples: 4
- [x] `solderMaskExpansion` (object) — samples: {...}
- [x] `startAngle` (int) — samples: 0, 270, 180
- [x] `startX` (object) — samples: {...}
- [x] `startY` (object) — samples: {...}
- [x] `tearDrop` (bool) — samples: false
- [x] `unionIndex` (int) — samples: 0
- [x] `uniqueId` (string) — samples: ""
- [x] `userRouted` (bool) — samples: true
- [x] `xCenter` (object) — samples: {...}
- [x] `yCenter` (object) — samples: {...}

---

## Pcb:Component (121 JSON properties, found in 1 files)

Model class: `PcbComponent` (91 properties)
DTO class: *(none — binary format, no DTO)*

- [x] `allowGlobalEdit` (bool) — samples: true
- [x] `axisCount` (int) — samples: 0
- [x] `channelOffset` (int) — samples: -1
- [x] `comment` (string) — samples: "Comment"
- [x] `commentAutoPosition` (int) — samples: 0
- [x] `commentOn` (bool) — samples: false
- [x] `componentKind` (int) — samples: 5
- [x] `defaultPCB3DModel` (string) — samples: ""
- [x] `enabled` (bool) — samples: true
- [x] `enablePartSwapping` (bool) — samples: false
- [x] `enablePinSwapping` (bool) — samples: false
- [x] `flippedOnLayer` (bool) — samples: false
- [x] `footprintConfigurableParameters_Encoded` (string) — samples: ""
- [x] `footprintConfiguratorName` (string) — samples: ""
- [x] `footprintDescription` (string) — samples: ""
- [x] `fPGADisplayMode` (int) — samples: 0
- [x] `groupNum` (int) — samples: 0
- [x] `height` (object) — samples: {...}
- [x] `isAssyTestpoint_Bottom` (bool) — samples: false
- [x] `isAssyTestpoint_Top` (bool) — samples: false
- [x] `isBGA` (bool) — samples: false
- [x] `isElectricalPrim` (bool) — samples: false
- [x] `isKeepout` (bool) — samples: false
- [x] `isPreRoute` (bool) — samples: false
- [x] `isTenting` (bool) — samples: false
- [x] `isTenting_Bottom` (bool) — samples: false
- [x] `isTenting_Top` (bool) — samples: false
- [x] `isTestpoint_Bottom` (bool) — samples: false
- [x] `isTestpoint_Top` (bool) — samples: false
- [x] `itemGUID` (string) — samples: "47D31154-D7E8-4245-9979-DC8B0C..."
- [x] `itemRevisionGUID` (string) — samples: "7D77378E-676F-4DF6-8A2A-29929A..."
- [x] `jumpersVisible` (bool) — samples: true
- [x] `layer` (int) — samples: 1
- [x] `layerUsed_top` (bool) — samples: true
- [x] `lockStrings` (bool) — samples: false
- [x] `modelHash` (string) — samples: ""
- [x] `moveable` (bool) — samples: true
- [x] `name` (string) — samples: "Designator5", "Designator4", "Designator3"
- [x] `nameAutoPosition` (int) — samples: 0
- [x] `nameOn` (bool) — samples: false
- [x] `packageSpecificHash` (string) — samples: "8E5AF912"
- [x] `pasteMaskExpansion` (object) — samples: {...}
- [x] `pattern` (string) — samples: "Fiducial-1mm"
- [x] `polygonOutline` (bool) — samples: false
- [x] `powerPlaneClearance` (object) — samples: {...}
- [x] `powerPlaneConnectStyle` (int) — samples: 0
- [x] `powerPlaneReliefExpansion` (object) — samples: {...}
- [x] `primitiveLock` (bool) — samples: true
- [x] `primitives` (array) — samples: [2 items]
- [x] `reliefAirGap` (object) — samples: {...}
- [x] `reliefConductorWidth` (object) — samples: {...}
- [x] `reliefEntries` (int) — samples: 4
- [x] `rotation` (int) — samples: 0
- [x] `solderMaskExpansion` (object) — samples: {...}
- [x] `sourceCompDesignItemID` (string) — samples: ""
- [x] `sourceComponentLibrary` (string) — samples: ""
- [x] `sourceDescription` (string) — samples: ""
- [x] `sourceDesignator` (string) — samples: ""
- [x] `sourceFootprintLibrary` (string) — samples: "Vault"
- [x] `sourceHierarchicalPath` (string) — samples: ""
- [x] `sourceLibReference` (string) — samples: ""
- [x] `sourceUniqueId` (string) — samples: ""
- [x] `tearDrop` (bool) — samples: false
- [x] `unionIndex` (int) — samples: 0
- [x] `uniqueId` (string) — samples: "MRJTFMKF", "SYYKWJJL", "RSREQBHS"
- [x] `userRouted` (bool) — samples: true
- [x] `vaultGUID` (string) — samples: "dd5c2b2b-8d4d-4ebe-ba18-cba45e..."
- [x] `x` (object) — samples: {...}
- [x] `y` (object) — samples: {...}

---

## Pcb:ComponentBody (105 JSON properties, found in 16 files)

Model class: `PcbComponentBody` (77 properties)
DTO class: *(none — binary format, no DTO)*

- [x] `allowGlobalEdit` (bool) — samples: true
- [x] `area` (int) — samples: 0
- [x] `axisCount` (int) — samples: 0
- [x] `bodyColor3D` (int) — samples: 8421504, 65280, 255
- [x] `bodyOpacity3D` (int) — samples: 1, 0
- [x] `bodyProjection` (int) — samples: 0
- [x] `cavityHeight` (object) — samples: {...}
- [x] `contourPoints` (array) — samples: [4 items]
- [x] `enabled` (bool) — samples: true
- [x] `holeCount` (int) — samples: 0
- [x] `isAssyTestpoint_Bottom` (bool) — samples: false
- [x] `isAssyTestpoint_Top` (bool) — samples: false
- [x] `isElectricalPrim` (bool) — samples: false
- [x] `isFreePrimitive` (bool) — samples: true
- [x] `isHidden` (bool) — samples: false
- [x] `isKeepout` (bool) — samples: false
- [x] `isPreRoute` (bool) — samples: false
- [x] `isSimpleRegion` (bool) — samples: true
- [x] `isTenting` (bool) — samples: false
- [x] `isTenting_Bottom` (bool) — samples: false
- [x] `isTenting_Top` (bool) — samples: false
- [x] `isTestpoint_Bottom` (bool) — samples: false
- [x] `isTestpoint_Top` (bool) — samples: false
- [x] `kind` (int) — samples: 0
- [x] `layer` (int) — samples: 69, 57
- [x] `mainContour` (array) — samples: [4 items]
- [x] `modelHasChanged` (bool) — samples: false
- [x] `modelType` (int) — samples: 1
- [x] `moveable` (bool) — samples: true
- [x] `name` (string) — samples: ""
- [x] `overallHeight` (object) — samples: {...}
- [x] `overrideColor` (bool) — samples: false
- [x] `pasteMaskExpansion` (object) — samples: {...}
- [x] `polygonOutline` (bool) — samples: false
- [x] `powerPlaneClearance` (object) — samples: {...}
- [x] `powerPlaneConnectStyle` (int) — samples: 2
- [x] `powerPlaneReliefExpansion` (object) — samples: {...}
- [x] `reliefAirGap` (object) — samples: {...}
- [x] `reliefConductorWidth` (object) — samples: {...}
- [x] `reliefEntries` (int) — samples: 4
- [x] `solderMaskExpansion` (object) — samples: {...}
- [x] `standoffHeight` (object) — samples: {...}
- [x] `tearDrop` (bool) — samples: false
- [x] `texture` (string) — samples: ""
- [ ] `textureCenter` (int) — samples: 0
- [x] `textureRotation` (int) — samples: 0
- [ ] `textureSize` (object) — samples: {...}
- [x] `unionIndex` (int) — samples: 0
- [x] `uniqueId` (string) — samples: ""
- [x] `userRouted` (bool) — samples: true

---

## Pcb:EmbeddedBoard (111 JSON properties, found in 2 files)

Model class: `PcbEmbeddedBoard` (33 properties)
DTO class: *(none — binary format, no DTO)*

- [ ] `allowGlobalEdit` (bool) — samples: true
- [x] `colCount` (int) — samples: 3
- [x] `colSpacing` (object) — samples: {...}
- [x] `documentPath` (string) — samples: "D:\SRC\ALTIUMSHARP\TESTDATA\SP...", "D:\SRC\ALTIUMSHARP\TESTDATA\US..."
- [ ] `enabled` (bool) — samples: true
- [ ] `isAssyTestpoint_Bottom` (bool) — samples: false
- [ ] `isAssyTestpoint_Top` (bool) — samples: false
- [ ] `isElectricalPrim` (bool) — samples: false
- [x] `isKeepout` (bool) — samples: false
- [ ] `isPreRoute` (bool) — samples: false
- [ ] `isTenting` (bool) — samples: false
- [ ] `isTenting_Bottom` (bool) — samples: false
- [ ] `isTenting_Top` (bool) — samples: false
- [ ] `isTestpoint_Bottom` (bool) — samples: false
- [ ] `isTestpoint_Top` (bool) — samples: false
- [x] `isViewport` (bool) — samples: true
- [x] `layer` (int) — samples: 1
- [x] `mirrorFlag` (bool) — samples: false
- [ ] `moveable` (bool) — samples: true
- [x] `originMode` (int) — samples: 1
- [ ] `pasteMaskExpansion` (object) — samples: {...}
- [x] `polygonOutline` (bool) — samples: false
- [ ] `powerPlaneClearance` (object) — samples: {...}
- [ ] `powerPlaneConnectStyle` (int) — samples: 0
- [ ] `powerPlaneReliefExpansion` (object) — samples: {...}
- [ ] `reliefAirGap` (object) — samples: {...}
- [ ] `reliefConductorWidth` (object) — samples: {...}
- [ ] `reliefEntries` (int) — samples: 4
- [x] `rotation` (int) — samples: 0
- [x] `rowCount` (int) — samples: 3, 4
- [x] `rowSpacing` (object) — samples: {...}
- [ ] `scale` (float) — samples: 7.68330477842477E-317, 4.76559516625283E-317
- [ ] `solderMaskExpansion` (object) — samples: {...}
- [ ] `tearDrop` (bool) — samples: false
- [x] `titleFontColor` (int) — samples: 0
- [x] `titleFontName` (string) — samples: ""
- [x] `titleFontSize` (int) — samples: 0
- [ ] `titleObject` (int) — samples: 0
- [ ] `transmitBoardShape` (bool) — samples: true
- [ ] `transmitDimensions` (bool) — samples: true
- [ ] `transmitDrillTable` (bool) — samples: true
- [ ] `transmitLayersEnabled_top` (bool) — samples: true
- [ ] `transmitLayerStackTable` (bool) — samples: true
- [ ] `transmitParametersCount` (int) — samples: 0
- [x] `unionIndex` (int) — samples: 0
- [ ] `uniqueId` (string) — samples: ""
- [x] `userRouted` (bool) — samples: true
- [x] `viewportTitle` (string) — samples: ""
- [x] `viewportVisible` (bool) — samples: true
- [x] `x1Location` (object) — samples: {...}
- [x] `x2Location` (object) — samples: {...}
- [x] `y1Location` (object) — samples: {...}
- [x] `y2Location` (object) — samples: {...}

---

## Pcb:Fill (93 JSON properties, found in 9 files)

Model class: `PcbFill` (41 properties)
DTO class: *(none — binary format, no DTO)*

- [x] `allowGlobalEdit` (bool) — samples: true
- [x] `enabled` (bool) — samples: true
- [x] `isAssyTestpoint_Bottom` (bool) — samples: false
- [x] `isAssyTestpoint_Top` (bool) — samples: false
- [x] `isElectricalPrim` (bool) — samples: false, true
- [x] `isFreePrimitive` (bool) — samples: true
- [x] `isHidden` (bool) — samples: false
- [x] `isKeepout` (bool) — samples: false
- [x] `isPreRoute` (bool) — samples: false
- [x] `isRedundant` (bool) — samples: false
- [x] `isTenting` (bool) — samples: false
- [x] `isTenting_Bottom` (bool) — samples: false
- [x] `isTenting_Top` (bool) — samples: false
- [x] `isTestpoint_Bottom` (bool) — samples: false
- [x] `isTestpoint_Top` (bool) — samples: false
- [x] `layer` (int) — samples: 33, 69, 1
- [x] `moveable` (bool) — samples: true
- [x] `net` (string) — samples: ""
- [x] `pasteMaskExpansion` (object) — samples: {...}
- [x] `polygonOutline` (bool) — samples: false
- [x] `powerPlaneClearance` (object) — samples: {...}
- [x] `powerPlaneConnectStyle` (int) — samples: 2, 0
- [x] `powerPlaneReliefExpansion` (object) — samples: {...}
- [x] `reliefAirGap` (object) — samples: {...}
- [x] `reliefConductorWidth` (object) — samples: {...}
- [x] `reliefEntries` (int) — samples: 4
- [x] `rotation` (int) — samples: 0, 180, 45
- [x] `solderMaskExpansion` (object) — samples: {...}
- [x] `tearDrop` (bool) — samples: false
- [x] `unionIndex` (int) — samples: 0
- [x] `uniqueId` (string) — samples: ""
- [x] `userRouted` (bool) — samples: true
- [x] `width` (object) — samples: {...}
- [x] `x1` (object) — samples: {...}
- [x] `x2` (object) — samples: {...}
- [x] `y1` (object) — samples: {...}
- [x] `y2` (object) — samples: {...}

---

## Pcb:Net (1 JSON properties, found in 1 files)

Model class: `PcbNet` (26 properties)
DTO class: *(none — binary format, no DTO)*

- [x] `name` (string) — samples: "GND", "VCC", "NET1"

---

## Pcb:Pad (141 JSON properties, found in 37 files)

Model class: `PcbPad` (111 properties)
DTO class: *(none — binary format, no DTO)*

- [x] `allowGlobalEdit` (bool) — samples: true
- [x] `botShape` (int) — samples: 1, 2, 3
- [x] `botXSize` (object) — samples: {...}
- [x] `botYSize` (object) — samples: {...}
- [x] `daisyChainStyle` (int) — samples: 0
- [x] `drillType` (int) — samples: 0
- [x] `enabled` (bool) — samples: true
- [x] `hasCornerRadiusChamfer` (bool) — samples: false, true
- [x] `hasCustomChamferedRectangle` (bool) — samples: false
- [x] `hasCustomDonut` (bool) — samples: false
- [x] `hasCustomMaskDonutShapes` (bool) — samples: false
- [x] `hasCustomMaskShapes` (bool) — samples: false
- [x] `hasCustomRoundedRectangle` (bool) — samples: false
- [x] `hasCustomShapes` (bool) — samples: false
- [x] `hasRoundedRectangularShapes` (bool) — samples: false, true
- [x] `holeNegativeTolerance` (object) — samples: {...}
- [x] `holePositiveTolerance` (object) — samples: {...}
- [x] `holeRotation` (int) — samples: 0
- [x] `holeSize` (object) — samples: {...}
- [x] `holeType` (int) — samples: 0, 2, 1
- [x] `holeWidth` (object) — samples: {...}
- [x] `isAssyTestpoint_Bottom` (bool) — samples: false
- [x] `isAssyTestpoint_Top` (bool) — samples: false
- [x] `isBottomPasteEnabled` (bool) — samples: true, false
- [x] `isCounterHole` (bool) — samples: false
- [x] `isElectricalPrim` (bool) — samples: true
- [x] `isFreePrimitive` (bool) — samples: true, false
- [x] `isHidden` (bool) — samples: false
- [x] `isKeepout` (bool) — samples: false
- [x] `isPadStack` (bool) — samples: false, true
- [x] `isPreRoute` (bool) — samples: false
- [x] `isSurfaceMount` (bool) — samples: true, false
- [x] `isTenting` (bool) — samples: false
- [x] `isTenting_Bottom` (bool) — samples: false
- [x] `isTenting_Top` (bool) — samples: false
- [x] `isTestpoint_Bottom` (bool) — samples: false
- [x] `isTestpoint_Top` (bool) — samples: false
- [x] `isTopPasteEnabled` (bool) — samples: true, false
- [x] `isVirtualPin` (bool) — samples: false
- [x] `jumperID` (int) — samples: 0
- [x] `layer` (int) — samples: 1, 74
- [x] `maxCSignalLayers` (object) — samples: {...}
- [x] `maxXSignalLayers` (object) — samples: {...}
- [x] `maxYSignalLayers` (object) — samples: {...}
- [x] `midShape` (int) — samples: 1, 2, 3
- [x] `midXSize` (object) — samples: {...}
- [x] `midYSize` (object) — samples: {...}
- [x] `mode` (int) — samples: 0, 2
- [x] `moveable` (bool) — samples: true
- [x] `multiLayerHighBits` (int) — samples: 0
- [x] `name` (string) — samples: "A1", "A3", "A5"
- [x] `ownerPart_ID` (int) — samples: 0
- [x] `ownerPartID` (int) — samples: 0
- [x] `padHasOffsetOnAny` (bool) — samples: false
- [x] `pasteMaskExpansion` (object) — samples: {...}
- [x] `pinPackageLength` (object) — samples: {...}
- [x] `plated` (bool) — samples: true, false
- [x] `polygonOutline` (bool) — samples: false
- [x] `powerPlaneClearance` (object) — samples: {...}
- [x] `powerPlaneConnectStyle` (int) — samples: 2, 0
- [x] `powerPlaneReliefExpansion` (object) — samples: {...}
- [x] `reliefAirGap` (object) — samples: {...}
- [x] `reliefConductorWidth` (object) — samples: {...}
- [x] `reliefEntries` (int) — samples: 4
- [x] `rotation` (int) — samples: 0, 90, 270
- [x] `solderMaskExpansion` (object) — samples: {...}
- [x] `solderMaskExpansionFromHoleEdge` (bool) — samples: false
- [x] `solderMaskExpansionFromHoleEdgeWithRule` (bool) — samples: false
- [x] `swapID_Pad` (string) — samples: "", "A"
- [x] `swapID_Part` (string) — samples: "", "1"
- [x] `swappedPadName` (string) — samples: ""
- [x] `tearDrop` (bool) — samples: false
- [x] `topShape` (int) — samples: 1, 2, 3
- [x] `topXSize` (object) — samples: {...}
- [x] `topYSize` (object) — samples: {...}
- [x] `unionIndex` (int) — samples: 0
- [x] `uniqueId` (string) — samples: "QBEIKIFQ", "FILLVBRX", "TNFMKREB"
- [x] `userRouted` (bool) — samples: true
- [x] `x` (object) — samples: {...}
- [x] `xPadOffsetAll` (object) — samples: {...}
- [x] `y` (object) — samples: {...}
- [x] `yPadOffsetAll` (object) — samples: {...}

---

## Pcb:Polygon (90 JSON properties, found in 1 files)

Model class: `PcbPolygon` (78 properties)
DTO class: *(none — binary format, no DTO)*

- [x] `allowGlobalEdit` (bool) — samples: true
- [x] `arcApproximation` (object) — samples: {...}
- [x] `arcPourMode` (bool) — samples: false
- [x] `areaSize` (int) — samples: 125000000000000
- [x] `autoGenerateName` (bool) — samples: false
- [x] `avoidObstacles` (bool) — samples: true
- [x] `avoidObsticles` (bool) — samples: true
- [x] `borderWidth` (object) — samples: {...}
- [x] `clipAcuteCorners` (bool) — samples: false
- [x] `drawDeadCopper` (bool) — samples: false
- [x] `drawRemovedIslands` (bool) — samples: false
- [x] `drawRemovedNecks` (bool) — samples: false
- [x] `enabled` (bool) — samples: true
- [x] `expandOutline` (bool) — samples: false
- [x] `grid` (object) — samples: {...}
- [x] `ignoreViolations` (bool) — samples: false
- [x] `isAssyTestpoint_Bottom` (bool) — samples: false
- [x] `isAssyTestpoint_Top` (bool) — samples: false
- [x] `isElectricalPrim` (bool) — samples: true
- [x] `isFreePrimitive` (bool) — samples: true
- [x] `isHidden` (bool) — samples: false
- [x] `isKeepout` (bool) — samples: false
- [x] `islandAreaThreshold` (int) — samples: 10
- [x] `isPreRoute` (bool) — samples: false
- [x] `isTenting` (bool) — samples: false
- [x] `isTenting_Bottom` (bool) — samples: false
- [x] `isTenting_Top` (bool) — samples: false
- [x] `isTestpoint_Bottom` (bool) — samples: false
- [x] `isTestpoint_Top` (bool) — samples: false
- [x] `layer` (int) — samples: 1
- [x] `minTrack` (object) — samples: {...}
- [x] `mitreCorners` (bool) — samples: false
- [x] `moveable` (bool) — samples: true
- [x] `name` (string) — samples: ""
- [x] `neckWidthThreshold` (object) — samples: {...}
- [x] `obeyPolygonCutout` (bool) — samples: false
- [x] `optimalVoidRotation` (bool) — samples: false
- [x] `pasteMaskExpansion` (object) — samples: {...}
- [x] `pointCount` (int) — samples: 4
- [x] `polygonOutline` (bool) — samples: false
- [x] `polygonType` (int) — samples: 0
- [ ] `polyHatchStyle` (int) — samples: 5
- [x] `poured` (bool) — samples: true
- [x] `pourIndex` (int) — samples: 0
- [x] `pourOver` (int) — samples: 2
- [x] `powerPlaneClearance` (object) — samples: {...}
- [x] `powerPlaneConnectStyle` (int) — samples: 0
- [x] `powerPlaneReliefExpansion` (object) — samples: {...}
- [x] `primitiveLock` (bool) — samples: true
- [x] `reliefAirGap` (object) — samples: {...}
- [x] `reliefConductorWidth` (object) — samples: {...}
- [x] `reliefEntries` (int) — samples: 4
- [x] `removeDead` (bool) — samples: false
- [x] `removeIslandsByArea` (bool) — samples: true
- [x] `removeNarrowNecks` (bool) — samples: true
- [x] `segments` (array) — samples: [4 items]
- [x] `solderMaskExpansion` (object) — samples: {...}
- [x] `tearDrop` (bool) — samples: false
- [x] `trackSize` (object) — samples: {...}
- [x] `unionIndex` (int) — samples: 0
- [x] `uniqueId` (string) — samples: ""
- [x] `useOctagons` (bool) — samples: false
- [x] `userRouted` (bool) — samples: true
- [x] `x` (object) — samples: {...}
- [x] `y` (object) — samples: {...}

---

## Pcb:Region (92 JSON properties, found in 16 files)

Model class: `PcbRegion` (60 properties)
DTO class: *(none — binary format, no DTO)*

- [x] `allowGlobalEdit` (bool) — samples: true
- [x] `arcApproximation` (object) — samples: {...}
- [x] `area` (int) — samples: 111599776800, 488519069627, 3561340056182523
- [x] `cavityHeight` (object) — samples: {...}
- [x] `contourPoints` (array) — samples: [9 items], [4 items]
- [x] `enabled` (bool) — samples: true
- [x] `holeCount` (int) — samples: 0, 2
- [x] `isAssyTestpoint_Bottom` (bool) — samples: false
- [x] `isAssyTestpoint_Top` (bool) — samples: false
- [x] `isElectricalPrim` (bool) — samples: false, true
- [x] `isFreePrimitive` (bool) — samples: true, false
- [x] `isHidden` (bool) — samples: false
- [x] `isKeepout` (bool) — samples: false, true
- [x] `isPreRoute` (bool) — samples: false
- [x] `isSimpleRegion` (bool) — samples: true, false
- [x] `isTenting` (bool) — samples: false
- [x] `isTenting_Bottom` (bool) — samples: false
- [x] `isTenting_Top` (bool) — samples: false
- [x] `isTestpoint_Bottom` (bool) — samples: false
- [x] `isTestpoint_Top` (bool) — samples: false
- [x] `kind` (int) — samples: 0, 1, 3
- [x] `layer` (int) — samples: 33, 1, 74
- [x] `mainContour` (array) — samples: [3 items], [37 items], [56 items]
- [x] `moveable` (bool) — samples: true
- [x] `name` (string) — samples: "", "Layer Stack Region 1", "Default Layer Stack Region"
- [x] `net` (string) — samples: ""
- [x] `pasteMaskExpansion` (object) — samples: {...}
- [x] `polygonOutline` (bool) — samples: false
- [x] `powerPlaneClearance` (object) — samples: {...}
- [x] `powerPlaneConnectStyle` (int) — samples: 2, 0
- [x] `powerPlaneReliefExpansion` (object) — samples: {...}
- [x] `reliefAirGap` (object) — samples: {...}
- [x] `reliefConductorWidth` (object) — samples: {...}
- [x] `reliefEntries` (int) — samples: 4
- [x] `solderMaskExpansion` (object) — samples: {...}
- [x] `tearDrop` (bool) — samples: false
- [x] `totalVertexCount` (int) — samples: 0
- [x] `unionIndex` (int) — samples: 0
- [x] `uniqueId` (string) — samples: ""
- [x] `userRouted` (bool) — samples: true
- [x] `virtualCutout` (bool) — samples: false

---

## Pcb:Text (142 JSON properties, found in 14 files)

Model class: `PcbText` (108 properties)
DTO class: *(none — binary format, no DTO)*

- [x] `advanceSnapping` (bool) — samples: true, false
- [x] `allowGlobalEdit` (bool) — samples: true
- [x] `barCodeBitPattern` (string) — samples: "100101101101011010101100101101...", "100101101101010101101100101101...", "100101101101011011010100101011..."
- [x] `barCodeFontName` (string) — samples: "Trebuchet MS", "Arial"
- [x] `barCodeFullHeight` (object) — samples: {...}
- [x] `barCodeFullWidth` (object) — samples: {...}
- [x] `barCodeInverted` (bool) — samples: true
- [x] `barCodeKind` (int) — samples: 1, 0, 4
- [x] `barCodeMinWidth` (object) — samples: {...}
- [x] `barCodeRenderMode` (int) — samples: 1
- [x] `barCodeShowText` (bool) — samples: false, true
- [x] `barCodeXMargin` (object) — samples: {...}
- [x] `barCodeYMargin` (object) — samples: {...}
- [x] `bold` (bool) — samples: true, false
- [x] `borderSpaceType` (int) — samples: 0, 1
- [x] `canEditMultilineRectSize` (bool) — samples: true
- [x] `charSet` (int) — samples: 1
- [x] `convertedString` (string) — samples: "Export: 15/02/2026 20:41:21", "SPI ISOLATOR PANEL.PCBDOC", "Altium 26.2.0.7"
- [x] `disableSpecialStringConversion` (bool) — samples: false
- [x] `enabled` (bool) — samples: true
- [x] `fontID` (int) — samples: 1, 7, 6
- [x] `fontName` (string) — samples: "Trebuchet MS", "Mooretronics", "Arial"
- [x] `inverted` (bool) — samples: false, true
- [x] `invertedTTTextBorder` (object) — samples: {...}
- [x] `invRectHeight` (int) — samples: 988970, 834605, 850595
- [x] `invRectWidth` (int) — samples: 11779145, 11760080, 6449555
- [x] `isAssyTestpoint_Bottom` (bool) — samples: false
- [x] `isAssyTestpoint_Top` (bool) — samples: false
- [x] `isComment` (bool) — samples: false
- [x] `isDesignator` (bool) — samples: false
- [x] `isElectricalPrim` (bool) — samples: false
- [x] `isFreePrimitive` (bool) — samples: true
- [x] `isHidden` (bool) — samples: false
- [x] `isKeepout` (bool) — samples: false
- [x] `isPreRoute` (bool) — samples: false
- [x] `isRedundant` (bool) — samples: false
- [x] `isTenting` (bool) — samples: false
- [x] `isTenting_Bottom` (bool) — samples: false
- [x] `isTenting_Top` (bool) — samples: false
- [x] `isTestpoint_Bottom` (bool) — samples: false
- [x] `isTestpoint_Top` (bool) — samples: false
- [x] `italic` (bool) — samples: false, true
- [x] `layer` (int) — samples: 33, 65, 64
- [x] `mirrored` (bool) — samples: false
- [x] `mirrorFlag` (bool) — samples: false, true
- [x] `moveable` (bool) — samples: true
- [x] `multiLine` (bool) — samples: false, true
- [x] `multilineTextAutoPosition` (int) — samples: 1, 5, 6
- [x] `multilineTextHeight` (object) — samples: {...}
- [x] `multilineTextResizeEnabled` (bool) — samples: false, true
- [x] `multilineTextWidth` (object) — samples: {...}
- [x] `pasteMaskExpansion` (object) — samples: {...}
- [x] `polygonOutline` (bool) — samples: false
- [x] `powerPlaneClearance` (object) — samples: {...}
- [x] `powerPlaneConnectStyle` (int) — samples: 0, 2
- [x] `powerPlaneReliefExpansion` (object) — samples: {...}
- [x] `reliefAirGap` (object) — samples: {...}
- [x] `reliefConductorWidth` (object) — samples: {...}
- [x] `reliefEntries` (int) — samples: 4
- [x] `rotation` (int) — samples: 360, 0, 45
- [x] `size` (object) — samples: {...}
- [x] `snapPointX` (object) — samples: {...}
- [x] `snapPointY` (object) — samples: {...}
- [x] `solderMaskExpansion` (object) — samples: {...}
- [x] `strokeFont` (int) — samples: 1
- [x] `tearDrop` (bool) — samples: false
- [x] `text` (string) — samples: "Export: 15/02/2026 20:41:21", "SPI ISOLATOR PANEL.PCBDOC", "Altium 26.2.0.7"
- [x] `textKind` (int) — samples: 1, 2, 0
- [x] `ttfInvertedTextJustify` (int) — samples: 78740, 0, 3
- [x] `ttfOffsetFromInvertedRect` (object) — samples: {...}
- [x] `ttfTextHeight` (object) — samples: 792120, 637755, 653745
- [x] `ttfTextWidth` (object) — samples: 11582295, 11563230, 6252705
- [x] `underlyingString` (string) — samples: "Export: '.Print_Date' '.Print_...", ".Pcb_File_Name_No_Path", "Altium '.Application_BuildNumb..."
- [x] `unionIndex` (int) — samples: 0
- [x] `uniqueId` (string) — samples: ""
- [x] `useInvertedRectangle` (bool) — samples: false, true
- [x] `userRouted` (bool) — samples: true
- [x] `useTTFonts` (bool) — samples: true, false
- [x] `width` (object) — samples: {...}
- [x] `wordWrap` (bool) — samples: false, true
- [x] `x` (object) — samples: {...}
- [x] `x1Location` (object) — samples: {...}
- [x] `x2Location` (object) — samples: {...}
- [x] `y` (object) — samples: {...}
- [x] `y1Location` (object) — samples: {...}
- [x] `y2Location` (object) — samples: {...}

---

## Pcb:Track (93 JSON properties, found in 26 files)

Model class: `PcbTrack` (40 properties)
DTO class: *(none — binary format, no DTO)*

- [x] `allowGlobalEdit` (bool) — samples: true
- [x] `enabled` (bool) — samples: true
- [x] `isAssyTestpoint_Bottom` (bool) — samples: false
- [x] `isAssyTestpoint_Top` (bool) — samples: false
- [x] `isElectricalPrim` (bool) — samples: false, true
- [x] `isFreePrimitive` (bool) — samples: true
- [x] `isHidden` (bool) — samples: false
- [x] `isKeepout` (bool) — samples: false, true
- [x] `isPreRoute` (bool) — samples: false
- [x] `isTenting` (bool) — samples: false
- [x] `isTenting_Bottom` (bool) — samples: false
- [x] `isTenting_Top` (bool) — samples: false
- [x] `isTestpoint_Bottom` (bool) — samples: false
- [x] `isTestpoint_Top` (bool) — samples: false
- [x] `layer` (int) — samples: 69, 71, 33
- [x] `moveable` (bool) — samples: true
- [x] `net` (string) — samples: ""
- [x] `pasteMaskExpansion` (object) — samples: {...}
- [x] `polygonOutline` (bool) — samples: false
- [x] `powerPlaneClearance` (object) — samples: {...}
- [x] `powerPlaneConnectStyle` (int) — samples: 2, 0
- [x] `powerPlaneReliefExpansion` (object) — samples: {...}
- [x] `reliefAirGap` (object) — samples: {...}
- [x] `reliefConductorWidth` (object) — samples: {...}
- [x] `reliefEntries` (int) — samples: 4
- [x] `solderMaskExpansion` (object) — samples: {...}
- [x] `tearDrop` (bool) — samples: false
- [x] `unionIndex` (int) — samples: 0
- [x] `uniqueId` (string) — samples: ""
- [x] `userRouted` (bool) — samples: true
- [x] `width` (object) — samples: {...}
- [x] `x1` (object) — samples: {...}
- [x] `x2` (object) — samples: {...}
- [x] `y1` (object) — samples: {...}
- [x] `y2` (object) — samples: {...}

---

## Pcb:Via (65 JSON properties, found in 7 files)

Model class: `PcbVia` (59 properties)
DTO class: *(none — binary format, no DTO)*

- [x] `allowGlobalEdit` (bool) — samples: true
- [x] `drillLayerPairType` (int) — samples: 0
- [x] `enabled` (bool) — samples: true
- [x] `height` (object) — samples: {...}
- [x] `highLayer` (int) — samples: 32, 2, 3
- [x] `holeNegativeTolerance` (object) — samples: {...}
- [x] `holePositiveTolerance` (object) — samples: {...}
- [x] `holeSize` (object) — samples: {...}
- [x] `isAssyTestpoint_Bottom` (bool) — samples: false
- [x] `isAssyTestpoint_Top` (bool) — samples: false
- [x] `isBackdrill` (bool) — samples: false
- [x] `isCounterHole` (bool) — samples: false
- [x] `isElectricalPrim` (bool) — samples: true
- [x] `isFreePrimitive` (bool) — samples: true
- [x] `isHidden` (bool) — samples: false
- [x] `isKeepout` (bool) — samples: false
- [x] `isPreRoute` (bool) — samples: false
- [x] `isTenting` (bool) — samples: false
- [x] `isTenting_Bottom` (bool) — samples: false
- [x] `isTenting_Top` (bool) — samples: false
- [x] `isTestpoint_Bottom` (bool) — samples: false
- [x] `isTestpoint_Top` (bool) — samples: false
- [x] `layer` (int) — samples: 74
- [x] `lowLayer` (int) — samples: 1, 2
- [x] `mode` (int) — samples: 0
- [x] `moveable` (bool) — samples: true
- [x] `pasteMaskExpansion` (object) — samples: {...}
- [x] `plated` (bool) — samples: true
- [x] `polygonOutline` (bool) — samples: false
- [x] `powerPlaneClearance` (object) — samples: {...}
- [x] `powerPlaneConnectStyle` (int) — samples: 0, 2
- [x] `powerPlaneReliefExpansion` (object) — samples: {...}
- [x] `reliefAirGap` (object) — samples: {...}
- [x] `reliefConductorWidth` (object) — samples: {...}
- [x] `reliefEntries` (int) — samples: 4
- [x] `size` (object) — samples: {...}
- [x] `solderMaskExpansion` (object) — samples: {...}
- [x] `solderMaskExpansionFromHoleEdge` (bool) — samples: false
- [x] `tearDrop` (bool) — samples: false
- [x] `unionIndex` (int) — samples: 0
- [x] `uniqueId` (string) — samples: ""
- [x] `userRouted` (bool) — samples: true
- [x] `x` (object) — samples: {...}
- [x] `y` (object) — samples: {...}

# Schematic Types

---

## Sch:Arc (29 JSON properties, found in 18 files)

Model class: `SchArc` (17 properties)
DTO class: `SchArcDto` (20 properties)

- [x] `areaColor` (int) — samples: 12632256
- [x] `color` (int) — samples: 16711680, 0, 16711935
- [x] `dimmed` (bool) — samples: false
- [x] `disabled` (bool) — samples: false
- [x] `endAngle` (float) — samples: 360, 161.829, 180
- [x] `graphicallyLocked` (bool) — samples: false
- [x] `lineWidth` (int) — samples: 1, 2
- [x] `location_x` (int) — samples: 30000000, 27000000, 74000000
- [x] `location_y` (int) — samples: 47500000, 43500000, 60500000
- [x] `ownerPartDisplayMode` (int) — samples: 0
- [x] `ownerPartId` (int) — samples: 1
- [x] `radius` (int) — samples: 456179, 284906, 998514
- [x] `startAngle` (float) — samples: 0, 198.265, 270
- [x] `uniqueId` (string) — samples: "JAJQDMEK", "ERPFXZUO", "WQNGFHBG"
- [x] `x` (int) — samples: 30000000, 27000000, 74000000
- [x] `y` (int) — samples: 47500000, 43500000, 60500000

---

## Sch:Bezier (13 JSON properties, found in 1 files)

Model class: `SchBezier` (14 properties)
DTO class: `SchBezierDto` (29 properties)

- [x] `areaColor` (int) — samples: 12632256
- [x] `color` (int) — samples: 0
- [x] `dimmed` (bool) — samples: false
- [x] `disabled` (bool) — samples: false
- [x] `graphicallyLocked` (bool) — samples: false
- [x] `lineWidth` (int) — samples: 2
- [x] `ownerPartDisplayMode` (int) — samples: 0
- [x] `ownerPartId` (int) — samples: 1
- [x] `uniqueId` (string) — samples: "SONTUTKW"
- [x] `vertexCount` (int) — samples: 4
- [x] `vertices` (array) — samples: [4 items]

---

## Sch:Blanket (30 JSON properties, found in 1 files)

Model class: `SchBlanket` (19 properties)
DTO class: `SchBlanketDto` (33 properties)

- [x] `areaColor` (int) — samples: 16777215
- [x] `color` (int) — samples: 255
- [x] `dimmed` (bool) — samples: false
- [x] `disabled` (bool) — samples: false
- [x] `graphicallyLocked` (bool) — samples: false
- [x] `isCollapsed` (bool) — samples: false
- [x] `isSolid` (bool) — samples: false
- [x] `lineStyle` (int) — samples: 1
- [x] `lineWidth` (int) — samples: 0
- [x] `location_x` (int) — samples: 53000000, 60000000
- [x] `location_y` (int) — samples: 37000000
- [x] `ownerPartDisplayMode` (int) — samples: 0
- [x] `ownerPartId` (int) — samples: -1
- [x] `parameters` (array) — samples: [0 items]
- [x] `transparent` (bool) — samples: true
- [x] `uniqueId` (string) — samples: "TIJMYFBY", "MTVKRDWQ"
- [x] `vertexCount` (int) — samples: 4
- [x] `vertices` (array) — samples: [4 items]

---

## Sch:Bus (6 JSON properties, found in 1 files)

Model class: `SchBus` (15 properties)
DTO class: `SchBusDto` (14 properties)

- [x] `color` (int) — samples: 8388608
- [x] `lineWidth` (int) — samples: 2
- [x] `uniqueId` (string) — samples: "GKLPRFJQ"
- [x] `vertexCount` (int) — samples: 0
- [x] `x1` (int) — samples: 0
- [x] `y1` (int) — samples: 0

---

## Sch:BusEntry (6 JSON properties, found in 1 files)

Model class: `SchBusEntry` (14 properties)
DTO class: `SchBusEntryDto` (19 properties)

- [x] `color` (int) — samples: 8388608
- [x] `uniqueId` (string) — samples: "VRHNRFJU"
- [x] `x1` (int) — samples: 20000000
- [x] `x2` (int) — samples: 21000000
- [x] `y1` (int) — samples: 10000000
- [x] `y2` (int) — samples: 11000000

---

## Sch:Component (85 JSON properties, found in 116 files)

Model class: `SchComponent` (86 properties)
DTO class: `SchComponentDto` (66 properties)

- [x] `alias_0` (string) — samples: ""
- [x] `aliasAsText` (string) — samples: ""
- [x] `aliasCount` (int) — samples: 0
- [x] `areaColor` (int) — samples: 11599871
- [x] `color` (int) — samples: 128
- [x] `comment` (string) — samples: "=Part Number", "=Value", "Test Point"
- [x] `componentKind` (int) — samples: 0, 5
- [x] `configurationParameters` (string) — samples: ""
- [x] `configuratorName` (string) — samples: ""
- [x] `currentPartId` (int) — samples: 1
- [x] `databaseLibraryName` (string) — samples: "*", "altiumlibrary.com.DbLib", "Original Circuit"
- [x] `databaseTableName` (string) — samples: "", "Voltage Regulators - Linear", "Capacitors - Ceramic - 0603"
- [x] `description` (string) — samples: "", "IC REG LINEAR 5V 100MA TSOT23-...", "CAP CER 1UF 25V X7R 0603"
- [x] `designator` (string) — samples: "IC?", "IC4", "C13"
- [x] `designatorLocked` (bool) — samples: false
- [x] `designItemId` (string) — samples: "", "LT1761IS5-5#TRMPBF", "GCM188R71E105KA64D"
- [x] `dimmed` (bool) — samples: false
- [x] `disabled` (bool) — samples: false
- [x] `displayFieldNames` (bool) — samples: false
- [x] `displayMode` (int) — samples: 0
- [x] `displayModeCount` (int) — samples: 1
- [x] `genericComponentTemplateGUID` (string) — samples: ""
- [x] `graphicallyLocked` (bool) — samples: false
- [x] `implementations` (array) — samples: [0 items], [1 items], [3 items]
- [x] `isMirrored` (bool) — samples: false, true
- [x] `isMultiPart` (bool) — samples: false, true
- [x] `isUnmanaged` (bool) — samples: true, false
- [x] `isUserConfigurable` (bool) — samples: true
- [x] `itemGUID` (string) — samples: "", "9BE5D5AE-9614-40AA-9CE5-D79A88...", "A9AE89CB-C2C7-400E-9FFE-222EDF..."
- [x] `libIdentifierKind` (int) — samples: 1, 2, 4
- [x] `libraryIdentifier` (string) — samples: "*", "altiumlibrary.com.DbLib/Voltag...", "altiumlibrary.com.DbLib/Capaci..."
- [x] `libraryPath` (string) — samples: "*"
- [x] `libReference` (string) — samples: "AD ADL5801", "AD LT1761-X S5", "Capacitor"
- [x] `location_x` (int) — samples: 0, 60000000, 47000000
- [x] `location_y` (int) — samples: 0, 41000000, 55000000
- [x] `orientation` (int) — samples: 0, 1, 3
- [x] `overideColors` (bool) — samples: false
- [x] `overrideColors` (bool) — samples: false
- [x] `ownerPartDisplayMode` (int) — samples: 0
- [x] `ownerPartId` (int) — samples: -1
- [x] `parameters` (array) — samples: [29 items], [30 items], [40 items]
- [x] `partCount` (int) — samples: 1, 2, 0
- [x] `partIdLocked` (bool) — samples: true
- [x] `pinColor` (int) — samples: 0
- [x] `pins` (array) — samples: [5 items], [2 items], [3 items]
- [x] `pinsMoveable` (bool) — samples: false
- [x] `primitives` (array) — samples: [25 items], [26 items], [50 items]
- [x] `revisionDetails` (string) — samples: ""
- [x] `revisionGUID` (string) — samples: "", "4B23757F-C4E5-4A42-B51C-6019C3...", "C56A7F0A-41C6-453B-BE7C-A80976..."
- [x] `revisionHRID` (string) — samples: "Unavailable", "CMP-003-000000-1", "CMP-002-000000-1"
- [x] `revisionState` (string) — samples: "Unknown", "Draft"
- [x] `revisionStatus` (string) — samples: ""
- [x] `sheetPartFileName` (string) — samples: "*"
- [x] `showHiddenFields` (bool) — samples: false
- [x] `showHiddenPins` (bool) — samples: false
- [x] `sourceLibraryName` (string) — samples: "*", "altiumlibrary.com.DbLib", "Original Circuit"
- [x] `symbolItemGUID` (string) — samples: ""
- [x] `symbolItemsGUID` (string) — samples: "", "2B62726B-CB0D-4962-8BFB-A6D849...", "BFDE95F6-6477-4EA4-9AA4-B67550..."
- [x] `symbolReference` (string) — samples: "AD ADL5801", "AD LT1761-X S5", "Capacitor"
- [x] `symbolRevisionGUID` (string) — samples: "", "F209C26A-D9CF-41A0-B98E-C944F2...", "3365A169-7C87-4555-A298-E880DC..."
- [x] `symbolVaultGUID` (string) — samples: ""
- [x] `targetFileName` (string) — samples: "*"
- [x] `uniqueId` (string) — samples: "RLCVYMCR", "JTYBZBIS", "HVHASCQR"
- [x] `useDBTableName` (bool) — samples: true
- [x] `useLibraryName` (bool) — samples: true
- [x] `variantOption` (int) — samples: 0
- [x] `vaultGUID` (string) — samples: "", "dd5c2b2b-8d4d-4ebe-ba18-cba45e..."
- [x] `vaultHRID` (string) — samples: "Unavailable", "Original Circuit"
- [x] `x` (int) — samples: 0, 60000000, 47000000
- [x] `y` (int) — samples: 0, 41000000, 55000000

---

## Sch:Designator (50 JSON properties, found in 7 files)

Model class: `SchParameter` (38 properties)
DTO class: `SchParameterDto` (39 properties)

- [x] `allowDatabaseSynchronize` (bool) — samples: true
- [x] `allowLibrarySynchronize` (bool) — samples: true
- [x] `areaColor` (int) — samples: 12632256
- [x] `autoposition` (bool) — samples: true
- [x] `color` (int) — samples: 8388608
- [x] `description` (string) — samples: ""
- [x] `dimmed` (bool) — samples: false
- [x] `disabled` (bool) — samples: false
- [x] `fontID` (int) — samples: 1
- [x] `graphicallyLocked` (bool) — samples: false
- [x] `isConfigurable` (bool) — samples: false
- [x] `isHidden` (bool) — samples: false
- [x] `isMirrored` (bool) — samples: false, true
- [x] `isRule` (bool) — samples: false
- [x] `isSystemParameter` (bool) — samples: false
- [x] `justification` (int) — samples: 0
- [x] `location_x` (int) — samples: 56000000, 47900000, 80900000
- [x] `location_y` (int) — samples: 45000000, 55100000, 41100000
- [x] `name` (string) — samples: "Designator"
- [x] `nameIsReadOnly` (bool) — samples: true
- [x] `orientation` (int) — samples: 0
- [x] `ownerPartDisplayMode` (int) — samples: 0
- [x] `ownerPartId` (int) — samples: -1
- [x] `paramType` (int) — samples: 0
- [x] `physicalDesignator` (string) — samples: ""
- [x] `readOnlyState` (int) — samples: 1
- [x] `showName` (bool) — samples: false
- [x] `text` (string) — samples: "IC4", "C13", "C16"
- [x] `textHorzAnchor` (int) — samples: 0
- [x] `textVertAnchor` (int) — samples: 0
- [x] `uniqueId` (string) — samples: "KWTIZIGL", "EVGEBYXK", "NFRXJVWP"
- [x] `valueIsReadOnly` (bool) — samples: false
- [x] `variantOption` (string) — samples: "OBJECT_REF"
- [x] `x` (int) — samples: 56000000, 47900000, 80900000
- [x] `y` (int) — samples: 45000000, 55100000, 41100000

---

## Sch:Ellipse (17 JSON properties, found in 12 files)

Model class: `SchEllipse` (18 properties)
DTO class: `SchEllipseDto` (22 properties)

- [x] `areaColor` (int) — samples: 16777215, 255, 32768
- [x] `color` (int) — samples: 0, 16711935, 16776960
- [x] `dimmed` (bool) — samples: false
- [x] `disabled` (bool) — samples: false
- [x] `graphicallyLocked` (bool) — samples: false
- [x] `isSolid` (bool) — samples: true, false
- [x] `lineWidth` (int) — samples: 2, 1
- [x] `ownerPartDisplayMode` (int) — samples: 0
- [x] `ownerPartId` (int) — samples: 1
- [x] `radius` (int) — samples: 2000000, 3000000, 300000
- [x] `secondaryRadius` (int) — samples: 2000000, 1500000, 300000
- [x] `transparent` (bool) — samples: false, true
- [x] `uniqueId` (string) — samples: "MCSMPVRR", "OWGALZSP", "JQTAEXSU"
- [x] `x` (int) — samples: 0, 2300000, 2800000
- [x] `y` (int) — samples: 0, 1500000, 2500000

---

## Sch:EllipticalArc (31 JSON properties, found in 5 files)

Model class: `SchEllipticalArc` (18 properties)
DTO class: `SchEllipticalArcDto` (23 properties)

- [x] `areaColor` (int) — samples: 12632256
- [x] `color` (int) — samples: 16711680, 255, 32768
- [x] `dimmed` (bool) — samples: false
- [x] `disabled` (bool) — samples: false
- [x] `endAngle` (float) — samples: 160.627, 180, 270
- [x] `graphicallyLocked` (bool) — samples: false
- [x] `lineWidth` (int) — samples: 1, 2
- [x] `location_x` (int) — samples: 73000000, 83000000, 29750000
- [x] `location_y` (int) — samples: 55400000, 25400000, 59000000
- [x] `ownerPartDisplayMode` (int) — samples: 0
- [x] `ownerPartId` (int) — samples: 1
- [x] `radius` (int) — samples: 971709, 250000
- [x] `radiusX` (int) — samples: 500000, 600000
- [x] `secondaryRadius` (int) — samples: 496965, 250000, 300000
- [x] `startAngle` (float) — samples: 18.875, 0, 45
- [x] `uniqueId` (string) — samples: "ONQZOORY", "DNXFEXNK", "UOCIYSRT"
- [x] `x` (int) — samples: 73000000, 83000000, 29750000
- [x] `y` (int) — samples: 55400000, 25400000, 59000000

---

## Sch:Image (33 JSON properties, found in 7 files)

Model class: `SchImage` (23 properties)
DTO class: `SchImageDto` (27 properties)

- [x] `areaColor` (int) — samples: 11599871
- [x] `color` (int) — samples: 0
- [x] `dimmed` (bool) — samples: false
- [x] `disabled` (bool) — samples: false
- [x] `embedImage` (bool) — samples: true
- [x] `fileName` (string) — samples: "newAltmLogo.bmp"
- [x] `graphicallyLocked` (bool) — samples: false
- [x] `isSolid` (bool) — samples: false
- [x] `keepAspect` (bool) — samples: false
- [x] `lineStyle` (int) — samples: 0
- [x] `lineWidth` (int) — samples: 0
- [x] `location_x` (int) — samples: 103500000
- [x] `location_y` (int) — samples: 3500000
- [x] `ownerPartDisplayMode` (int) — samples: 0
- [x] `ownerPartId` (int) — samples: -1
- [x] `transparent` (bool) — samples: false
- [x] `uniqueId` (string) — samples: "OSWHBIFV", "CANLYZFE", "FRSAHRYE"
- [x] `x1` (int) — samples: 103500000
- [x] `x2` (int) — samples: 112500000
- [x] `y1` (int) — samples: 3500000
- [x] `y2` (int) — samples: 7500000

---

## Sch:Junction (5 JSON properties, found in 1 files)

Model class: `SchJunction` (14 properties)
DTO class: `SchJunctionDto` (16 properties)

- [x] `color` (int) — samples: 128
- [x] `size` (int) — samples: 2
- [x] `uniqueId` (string) — samples: "NFXNVJUO"
- [x] `x` (int) — samples: 15000000
- [x] `y` (int) — samples: 10000000

---

## Sch:Label (33 JSON properties, found in 38 files)

Model class: `SchLabel` (19 properties)
DTO class: `SchLabelDto` (21 properties)

- [x] `areaColor` (int) — samples: 12632256
- [x] `color` (int) — samples: 8388608, 128, 0
- [x] `dimmed` (bool) — samples: false
- [x] `disabled` (bool) — samples: false
- [x] `fontID` (int) — samples: 1, 26, 27
- [x] `graphicallyLocked` (bool) — samples: false
- [x] `isMirrored` (bool) — samples: false, true
- [x] `justification` (int) — samples: 0, 4, 3
- [x] `location_x` (int) — samples: 85600000, 92500000, 88200000
- [x] `location_y` (int) — samples: 3000000, 7000000, 6000000
- [x] `orientation` (int) — samples: 0, 1, 2
- [x] `ownerPartDisplayMode` (int) — samples: 0
- [x] `ownerPartId` (int) — samples: -1, 1
- [x] `text` (string) — samples: "=sheetnumber", "=organization", "=address1"
- [x] `uniqueId` (string) — samples: "LKPHHESH", "CUIMDEQN", "YIZQBLKI"
- [x] `x` (int) — samples: 85600000, 92500000, 88200000
- [x] `y` (int) — samples: 3000000, 7000000, 6000000

---

## Sch:Line (16 JSON properties, found in 41 files)

Model class: `SchLine` (16 properties)
DTO class: `SchLineDto` (21 properties)

- [x] `areaColor` (int) — samples: 12632256
- [x] `color` (int) — samples: 0, 255, 32768
- [x] `dimmed` (bool) — samples: false
- [x] `disabled` (bool) — samples: false
- [x] `graphicallyLocked` (bool) — samples: false
- [x] `lineStyle` (int) — samples: 0, 1, 2
- [x] `lineWidth` (int) — samples: 2, 1, 3
- [x] `ownerPartDisplayMode` (int) — samples: 0
- [x] `ownerPartId` (int) — samples: 1
- [x] `uniqueId` (string) — samples: "LBLMCLKI", "QHGUNEJL", "CYIWTFPT"
- [x] `x1` (int) — samples: -1000000, 1000000, 0
- [x] `x2` (int) — samples: -1000000, 1000000, 2000000
- [x] `y1` (int) — samples: -1000000, 1000000, 2000000
- [x] `y2` (int) — samples: 1000000, 2000000, -2000000

---

## Sch:NetLabel (33 JSON properties, found in 6 files)

Model class: `SchNetLabel` (18 properties)
DTO class: `SchNetLabelDto` (20 properties)

- [x] `areaColor` (int) — samples: 12632256
- [x] `color` (int) — samples: 128
- [x] `dimmed` (bool) — samples: false
- [x] `disabled` (bool) — samples: false
- [x] `fontID` (int) — samples: 1
- [x] `graphicallyLocked` (bool) — samples: false
- [x] `isMirrored` (bool) — samples: false
- [x] `justification` (int) — samples: 0
- [x] `location_x` (int) — samples: 45000000, 40000000, 67000000
- [x] `location_y` (int) — samples: 42000000, 57000000, 26000000
- [x] `orientation` (int) — samples: 0
- [x] `ownerPartDisplayMode` (int) — samples: 0
- [x] `ownerPartId` (int) — samples: -1
- [x] `text` (string) — samples: "VREG_SHDN", "SD_5VREG", "SD_3V3REG"
- [x] `uniqueId` (string) — samples: "UUYLESPI", "FGZGWFIL", "KHLDELGJ"
- [x] `x` (int) — samples: 45000000, 40000000, 67000000
- [x] `y` (int) — samples: 42000000, 57000000, 26000000

---

## Sch:NoERC (26 JSON properties, found in 2 files)

Model class: `SchNoErc` (18 properties)
DTO class: `SchNoErcDto` (20 properties)

- [x] `areaColor` (int) — samples: 12632256
- [x] `color` (int) — samples: 255
- [x] `dimmed` (bool) — samples: false
- [x] `disabled` (bool) — samples: false
- [x] `graphicallyLocked` (bool) — samples: false
- [x] `location_x` (int) — samples: 40000000, 55000000
- [x] `location_y` (int) — samples: 34000000, 33000000, 32000000
- [x] `orientation` (int) — samples: 1
- [x] `ownerPartDisplayMode` (int) — samples: 0
- [x] `ownerPartId` (int) — samples: -1
- [x] `symbol` (int) — samples: 35
- [x] `uniqueId` (string) — samples: "ZWQXRJBM", "NMRTGTUC", "MDQBPYDN"
- [x] `x` (int) — samples: 40000000, 55000000, 25000000
- [x] `y` (int) — samples: 34000000, 33000000, 32000000

---

## Sch:Parameter (45 JSON properties, found in 2 files)

Model class: `SchParameter` (38 properties)
DTO class: `SchParameterDto` (39 properties)

- [x] `areaColor` (int) — samples: 12632256
- [x] `autoposition` (bool) — samples: true
- [x] `color` (int) — samples: 8388608
- [x] `description` (string) — samples: ""
- [x] `dimmed` (bool) — samples: false
- [x] `disabled` (bool) — samples: false
- [x] `fontID` (int) — samples: 1
- [x] `graphicallyLocked` (bool) — samples: false
- [x] `isConfigurable` (bool) — samples: false
- [x] `isHidden` (bool) — samples: true, false
- [x] `isMirrored` (bool) — samples: false
- [x] `isRule` (bool) — samples: false
- [x] `isSystemParameter` (bool) — samples: false
- [x] `justification` (int) — samples: 0
- [x] `location_x` (int) — samples: 52391535, 57460318
- [x] `location_y` (int) — samples: 50000000
- [x] `name` (string) — samples: "ClassName", "CurrentTime", "CurrentDate"
- [x] `orientation` (int) — samples: 0
- [x] `ownerPartDisplayMode` (int) — samples: 0
- [x] `ownerPartId` (int) — samples: -1
- [x] `paramType` (int) — samples: 0
- [x] `readOnlyState` (int) — samples: 0
- [x] `showName` (bool) — samples: false
- [x] `text` (string) — samples: "50R", "FANOUT", "*"
- [x] `textHorzAnchor` (int) — samples: 0
- [x] `textVertAnchor` (int) — samples: 0
- [x] `uniqueId` (string) — samples: "MVIJZHEV", "HHQCBZXY", "BNHIUVBJ"
- [x] `x` (int) — samples: 52391535, 57460318, 0
- [x] `y` (int) — samples: 50000000, 0, 1000000

---

## Sch:ParameterSet (27 JSON properties, found in 1 files)

Model class: `SchParameterSet` (20 properties)
DTO class: `SchParameterSetDto` (21 properties)

- [x] `areaColor` (int) — samples: 12632256
- [x] `color` (int) — samples: 255
- [x] `dimmed` (bool) — samples: false
- [x] `disabled` (bool) — samples: false
- [x] `graphicallyLocked` (bool) — samples: false
- [x] `location_x` (int) — samples: 54000000, 61000000
- [x] `location_y` (int) — samples: 51000000
- [x] `orientation` (int) — samples: 1
- [x] `ownerPartDisplayMode` (int) — samples: 0
- [x] `ownerPartId` (int) — samples: -1
- [x] `parameters` (array) — samples: [1 items]
- [x] `style` (int) — samples: 0
- [x] `uniqueId` (string) — samples: "FLOSZHIJ", "LUUWRWTZ"
- [x] `x` (int) — samples: 54000000, 61000000
- [x] `y` (int) — samples: 51000000

---

## Sch:Pie (17 JSON properties, found in 2 files)

Model class: `SchPie` (19 properties)
DTO class: `SchPieDto` (22 properties)

- [x] `areaColor` (int) — samples: 65535, 16776960, 16711935
- [x] `color` (int) — samples: 0, 16711935, 16776960
- [x] `dimmed` (bool) — samples: false
- [x] `disabled` (bool) — samples: false
- [x] `endAngle` (int) — samples: 90, 180, 270
- [x] `graphicallyLocked` (bool) — samples: false
- [x] `isSolid` (bool) — samples: true, false
- [x] `lineWidth` (int) — samples: 1, 2, 3
- [x] `ownerPartDisplayMode` (int) — samples: 0
- [x] `ownerPartId` (int) — samples: 1
- [x] `radius` (int) — samples: 600000, 800000
- [x] `startAngle` (int) — samples: 0, 45, 90
- [x] `uniqueId` (string) — samples: "IVARIDUY", "LXSHXAMB", "JWTQQCTR"
- [x] `x` (int) — samples: -2500000, 0, 2500000
- [x] `y` (int) — samples: -1500000, 2500000, -500000

---

## Sch:Pin (62 JSON properties, found in 98 files)

Model class: `SchPin` (52 properties)
DTO class: `SchPinDto` (52 properties)

- [x] `areaColor` (int) — samples: 12632256
- [x] `color` (int) — samples: 0
- [x] `defaultValue` (string) — samples: "", "3.3V", "0V"
- [x] `description` (string) — samples: "", "Input pin", "Output pin"
- [x] `designator` (string) — samples: "1", "2", "3"
- [x] `designator_CustomColor` (int) — samples: 0
- [x] `designator_CustomFontID` (int) — samples: 1, 2
- [x] `designator_CustomPosition_Margin` (int) — samples: 0
- [x] `designator_CustomPosition_RotationAnchor` (int) — samples: 0
- [x] `designator_CustomPosition_RotationRelative` (int) — samples: 0
- [x] `designator_FontMode` (int) — samples: 0
- [x] `designator_PositionMode` (int) — samples: 0
- [x] `dimmed` (bool) — samples: false
- [x] `disabled` (bool) — samples: false
- [x] `electrical` (int) — samples: 4, 0, 2
- [x] `formalType` (int) — samples: 1, 0
- [x] `graphicallyLocked` (bool) — samples: false
- [x] `hiddenNetName` (string) — samples: "", "VCC", "GND"
- [x] `isHidden` (bool) — samples: false, true
- [x] `location_x` (int) — samples: -5000000, 3000000, 56000000
- [x] `location_y` (int) — samples: -2000000, -3000000, 4000000
- [x] `name` (string) — samples: "GND", "LOIP", "LOIN"
- [x] `name_CustomColor` (int) — samples: 0
- [x] `name_CustomFontID` (int) — samples: 1, 2, 28
- [x] `name_CustomPosition_Margin` (int) — samples: 0, 500000, 300000
- [x] `name_CustomPosition_RotationAnchor` (int) — samples: 0
- [x] `name_CustomPosition_RotationRelative` (int) — samples: 0
- [x] `name_FontMode` (int) — samples: 0, 1
- [x] `name_PositionMode` (int) — samples: 0, 1
- [x] `orientation` (int) — samples: 2, 0, 3
- [x] `ownerPartDisplayMode` (int) — samples: 0
- [x] `ownerPartId` (int) — samples: 1, 2
- [x] `pinLength` (int) — samples: 3000000, 1000000, 3200000
- [x] `pinPackageLength` (int) — samples: 0
- [x] `propagationDelay` (int) — samples: 0
- [x] `showDesignator` (bool) — samples: true, false
- [x] `showName` (bool) — samples: true, false
- [x] `swapId_Pair` (string) — samples: ""
- [x] `swapId_Part` (string) — samples: ""
- [x] `swapId_PartPin` (string) — samples: "", "A1", "S"
- [x] `swapId_Pin` (string) — samples: ""
- [x] `symbol_Inner` (int) — samples: 0, 3, 1
- [x] `symbol_InnerEdge` (int) — samples: 0
- [x] `symbol_LineWidth` (int) — samples: 0, 1
- [x] `symbol_Outer` (int) — samples: 0, 3, 4
- [x] `symbol_OuterEdge` (int) — samples: 0
- [x] `uniqueId` (string) — samples: "XTMVFXUS", "YDPIEEBQ", "QQLHWJMD"
- [x] `width` (int) — samples: 1
- [x] `x` (int) — samples: -5000000, 3000000, 56000000
- [x] `y` (int) — samples: -2000000, -3000000, 4000000

---

## Sch:Polygon (29 JSON properties, found in 19 files)

Model class: `SchPolygon` (16 properties)
DTO class: `SchPolygonDto` (31 properties)

- [x] `areaColor` (int) — samples: 11599871, 16777215, 255
- [x] `color` (int) — samples: 128, 0, 16711935
- [x] `dimmed` (bool) — samples: false
- [x] `disabled` (bool) — samples: false
- [x] `graphicallyLocked` (bool) — samples: false
- [x] `isSolid` (bool) — samples: true, false
- [x] `lineWidth` (int) — samples: 0, 3, 2
- [x] `location` (mixed) — samples: null
- [x] `location_x` (int) — samples: 82000000
- [x] `location_y` (int) — samples: 40000000
- [x] `ownerPartDisplayMode` (int) — samples: 0
- [x] `ownerPartId` (int) — samples: 1
- [x] `transparent` (bool) — samples: false
- [x] `uniqueId` (string) — samples: "SZTDLGIL", "SIUIBRGT", "GFWJEIAH"
- [x] `vertexCount` (int) — samples: 3, 4
- [x] `vertices` (array) — samples: [3 items], [4 items]

---

## Sch:Polyline (33 JSON properties, found in 10 files)

Model class: `SchPolyline` (20 properties)
DTO class: `SchPolylineDto` (35 properties)

- [x] `areaColor` (int) — samples: 12632256
- [x] `color` (int) — samples: 0, 16711680, 255
- [x] `dimmed` (bool) — samples: false
- [x] `disabled` (bool) — samples: false
- [x] `endLineShape` (int) — samples: 0, 1, 2
- [x] `graphicallyLocked` (bool) — samples: false
- [x] `isSolid` (bool) — samples: true
- [x] `lineShapeSize` (int) — samples: 0, 2, 3
- [x] `lineStyle` (int) — samples: 0, 1
- [x] `lineWidth` (int) — samples: 0, 1, 2
- [x] `location` (mixed) — samples: null
- [x] `location_x` (int) — samples: 103000000, 67000000, 74000000
- [x] `location_y` (int) — samples: 8000000, 6000000, 3000000
- [x] `ownerPartDisplayMode` (int) — samples: 0
- [x] `ownerPartId` (int) — samples: -1, 1
- [x] `startLineShape` (int) — samples: 0, 1, 4
- [x] `transparent` (bool) — samples: false
- [x] `uniqueId` (string) — samples: "NAKICLVN", "GASPXNXY", "ZRWTRETM"
- [x] `vertexCount` (int) — samples: 3, 2, 5
- [x] `vertices` (array) — samples: [3 items], [2 items], [5 items]

---

## Sch:Port (41 JSON properties, found in 5 files)

Model class: `SchPort` (29 properties)
DTO class: `SchPortDto` (31 properties)

- [x] `alignment` (int) — samples: 2, 1
- [x] `areaColor` (int) — samples: 8454143
- [x] `autoSize` (bool) — samples: false
- [x] `borderWidth` (int) — samples: 0
- [x] `color` (int) — samples: 128
- [x] `connectedEnd` (int) — samples: 1, 2
- [x] `crossReference` (string) — samples: "Overview[3D]", "", "Overview[3B]"
- [x] `dimmed` (bool) — samples: false
- [x] `disabled` (bool) — samples: false
- [x] `fontID` (int) — samples: 1
- [x] `graphicallyLocked` (bool) — samples: false
- [x] `harnessColor` (int) — samples: 15187117
- [x] `harnessType` (string) — samples: ""
- [x] `height` (int) — samples: 1000000
- [x] `iOType` (int) — samples: 1, 2, 3
- [x] `isCustomStyle` (bool) — samples: false
- [x] `location_x` (int) — samples: 65000000, 40000000, 100000000
- [x] `location_y` (int) — samples: 55000000, 40000000, 39000000
- [x] `name` (string) — samples: "ERR_5V", "CS", "SCLK"
- [x] `ownerPartDisplayMode` (int) — samples: 0
- [x] `ownerPartId` (int) — samples: -1
- [x] `showNetName` (bool) — samples: true
- [x] `style` (int) — samples: 0, 1, 2
- [x] `textColor` (int) — samples: 128
- [x] `uniqueId` (string) — samples: "TEYVCIQX", "USWWMRNI", "HSRICOFC"
- [x] `width` (int) — samples: 5000000, 7000000
- [x] `x` (int) — samples: 65000000, 40000000, 100000000
- [x] `y` (int) — samples: 55000000, 40000000, 39000000

---

## Sch:PowerObject (8 JSON properties, found in 1 files)

Model class: `SchPowerObject` (22 properties)
DTO class: `SchPowerObjectDto` (24 properties)

- [x] `color` (int) — samples: 128
- [x] `orientation` (int) — samples: 0
- [x] `showNetName` (bool) — samples: true
- [x] `style` (int) — samples: 2, 4, 6
- [x] `text` (string) — samples: "VCC", "GND", "EARTH"
- [x] `uniqueId` (string) — samples: "TRZMEXTU", "DFZSSQBI", "QOSPAMGY"
- [x] `x` (int) — samples: 5000000, 10000000, 15000000
- [x] `y` (int) — samples: 5000000

---

## Sch:PowerPort (36 JSON properties, found in 7 files)

Model class: `SchPowerObject` (22 properties)
DTO class: `SchPowerObjectDto` (24 properties)

- [x] `areaColor` (int) — samples: 12632256
- [x] `color` (int) — samples: 128
- [x] `dimmed` (bool) — samples: false
- [x] `disabled` (bool) — samples: false
- [x] `fontID` (int) — samples: 1
- [x] `graphicallyLocked` (bool) — samples: false
- [x] `isCustomStyle` (bool) — samples: false
- [x] `isMirrored` (bool) — samples: false
- [x] `justification` (int) — samples: 0
- [x] `location_x` (int) — samples: 52000000, 42000000, 80000000
- [x] `location_y` (int) — samples: 35000000, 59000000, 47000000
- [x] `orientation` (int) — samples: 3, 1
- [x] `ownerPartDisplayMode` (int) — samples: 0
- [x] `ownerPartId` (int) — samples: -1
- [x] `showNetName` (bool) — samples: true
- [x] `style` (int) — samples: 4, 2
- [x] `text` (string) — samples: "GND", "6V5", "5V"
- [x] `uniqueId` (string) — samples: "KVIPESTP", "XUUZIOQC", "OTZAVFFU"
- [x] `x` (int) — samples: 52000000, 42000000, 80000000
- [x] `y` (int) — samples: 35000000, 59000000, 47000000

---

## Sch:Rectangle (30 JSON properties, found in 64 files)

Model class: `SchRectangle` (18 properties)
DTO class: `SchRectangleDto` (24 properties)

- [x] `areaColor` (int) — samples: 11599871, 16777215, 255
- [x] `color` (int) — samples: 128, 0, 255
- [x] `dimmed` (bool) — samples: false
- [x] `disabled` (bool) — samples: false
- [x] `graphicallyLocked` (bool) — samples: false
- [x] `isSolid` (bool) — samples: true, false
- [x] `lineStyle` (int) — samples: 0, 1, 2
- [x] `lineWidth` (int) — samples: 0, 1, 2
- [x] `location_x` (int) — samples: -5000000, 56000000, 35000000
- [x] `location_y` (int) — samples: -13000000, 37000000, 40000000
- [x] `ownerPartDisplayMode` (int) — samples: 0
- [x] `ownerPartId` (int) — samples: 1, 2
- [x] `transparent` (bool) — samples: false, true
- [x] `uniqueId` (string) — samples: "KVLDCNQB", "RPQIHWIT", "KPLTGESC"
- [x] `x1` (int) — samples: -5000000, 56000000, 35000000
- [x] `x2` (int) — samples: 3000000, 64000000, 38000000
- [x] `y1` (int) — samples: -13000000, 37000000, 40000000
- [x] `y2` (int) — samples: 13000000, 45000000, 44000000

---

## Sch:RoundRectangle (20 JSON properties, found in 4 files)

Model class: `SchRoundedRectangle` (20 properties)
DTO class: `SchRoundedRectangleDto` (27 properties)

- [x] `areaColor` (int) — samples: 16777215, 255, 32768
- [x] `color` (int) — samples: 0, 16711935, 255
- [x] `cornerXRadius` (int) — samples: 500000, 100000, 300000
- [x] `cornerYRadius` (int) — samples: 500000, 100000, 300000
- [x] `dimmed` (bool) — samples: false
- [x] `disabled` (bool) — samples: false
- [x] `graphicallyLocked` (bool) — samples: false
- [x] `isSolid` (bool) — samples: false, true
- [x] `lineStyle` (int) — samples: 0, 1
- [x] `lineWidth` (int) — samples: 2, 1, 3
- [x] `ownerPartDisplayMode` (int) — samples: 0
- [x] `ownerPartId` (int) — samples: 1
- [x] `transparent` (bool) — samples: false, true
- [x] `uniqueId` (string) — samples: "DVPSXVSO", "HXJCTHMF", "CJHMUPYA"
- [x] `x1` (int) — samples: -2000000, -3000000, -500000
- [x] `x2` (int) — samples: 2000000, -1000000, 1500000
- [x] `y1` (int) — samples: -1000000, 1000000, -500000
- [x] `y2` (int) — samples: 1000000, 2000000, 500000

---

## Sch:SheetEntry (37 JSON properties, found in 1 files)

Model class: `SchSheetEntry` (23 properties)
DTO class: `SchSheetEntryDto` (23 properties)

- [x] `areaColor` (int) — samples: 8454143
- [x] `arrowKind` (int) — samples: 0
- [x] `color` (int) — samples: 128
- [x] `dimmed` (bool) — samples: false
- [x] `disabled` (bool) — samples: false
- [x] `distanceFromTop` (int) — samples: 1000000, 2000000, 3000000
- [x] `graphicallyLocked` (bool) — samples: false
- [x] `harnessColor` (int) — samples: 15187117
- [x] `harnessType` (string) — samples: ""
- [x] `iOType` (int) — samples: 2, 1
- [x] `location_x` (int) — samples: 64000000, 79000000, 40000000
- [x] `location_y` (int) — samples: 38000000, 37000000, 36000000
- [x] `name` (string) — samples: "CS", "SCLK", "MOSI"
- [x] `ownerPartDisplayMode` (int) — samples: 0
- [x] `ownerPartId` (int) — samples: -1
- [x] `side` (int) — samples: 0, 1
- [x] `style` (int) — samples: 0
- [x] `textColor` (int) — samples: 128
- [x] `textFontID` (int) — samples: 1
- [x] `textStyle` (int) — samples: 0
- [x] `uniqueId` (string) — samples: "YUEWHLMN", "SNRJXHHH", "WIPWSPME"
- [x] `x` (int) — samples: 64000000, 79000000, 40000000
- [x] `y` (int) — samples: 38000000, 37000000, 36000000

---

## Sch:SheetSymbol (40 JSON properties, found in 1 files)

Model class: `SchSheetSymbol` (33 properties)
DTO class: `SchSheetSymbolDto` (31 properties)

- [x] `areaColor` (int) — samples: 8454016
- [x] `color` (int) — samples: 128
- [x] `designItemId` (string) — samples: ""
- [x] `dimmed` (bool) — samples: false
- [x] `disabled` (bool) — samples: false
- [x] `entries` (array) — samples: [5 items], [0 items], [8 items]
- [x] `graphicallyLocked` (bool) — samples: false
- [x] `isSolid` (bool) — samples: true
- [x] `itemGUID` (string) — samples: ""
- [x] `libIdentifierKind` (int) — samples: 0
- [x] `libraryIdentifier` (string) — samples: ""
- [x] `lineWidth` (int) — samples: 0
- [x] `location_x` (int) — samples: 64000000, 40000000
- [x] `location_y` (int) — samples: 39000000, 26000000, 44000000
- [x] `ownerPartDisplayMode` (int) — samples: 0
- [x] `ownerPartId` (int) — samples: -1
- [x] `revisionGUID` (string) — samples: ""
- [x] `sheetFileName` (string) — samples: "DAC.SchDoc", "Power Supply.SchDoc", "Level Shifter.SchDoc"
- [x] `sheetName` (string) — samples: "DAC", "PSU", "SPI_SHIFT"
- [x] `showHiddenFields` (bool) — samples: false
- [x] `sourceLibraryName` (string) — samples: ""
- [x] `symbolType` (int) — samples: 0
- [x] `uniqueId` (string) — samples: "QTLUSBIY", "FFPNYVYE", "TUJYNILL"
- [x] `vaultGUID` (string) — samples: ""
- [x] `x` (int) — samples: 64000000, 40000000
- [x] `xSize` (int) — samples: 15000000
- [x] `y` (int) — samples: 39000000, 26000000, 44000000
- [x] `ySize` (int) — samples: 5000000

---

## Sch:TextFrame (40 JSON properties, found in 4 files)

Model class: `SchTextFrame` (27 properties)
DTO class: `SchTextFrameDto` (33 properties)

- [x] `alignment` (int) — samples: 1, 0
- [x] `areaColor` (int) — samples: 16777215, 65535, 16776960
- [x] `clipToRect` (bool) — samples: true
- [x] `color` (int) — samples: 0, 255, 16711680
- [x] `dimmed` (bool) — samples: false
- [x] `disabled` (bool) — samples: false
- [x] `fontID` (int) — samples: 1
- [x] `graphicallyLocked` (bool) — samples: false
- [x] `isSolid` (bool) — samples: true, false
- [x] `lineStyle` (int) — samples: 0, 1
- [x] `lineWidth` (int) — samples: 0, 1, 2
- [x] `location_x` (int) — samples: 74000000, 30000000
- [x] `location_y` (int) — samples: 15000000, 4000000
- [x] `ownerPartDisplayMode` (int) — samples: 0
- [x] `ownerPartId` (int) — samples: -1, 1
- [x] `showBorder` (bool) — samples: false, true
- [x] `text` (string) — samples: "@{"Id":"SFLTOPQN\YZIFBBWC","Ob...", "Design Requires 1x Jumpers", "Test Frame"
- [x] `textColor` (int) — samples: 0, 16711680, 255
- [x] `textMargin` (int) — samples: 5, 300000, 100000
- [x] `transparent` (bool) — samples: false
- [x] `uniqueId` (string) — samples: "YLAQFSQD", "KDAGUPUJ", "LSYOFITV"
- [x] `wordWrap` (bool) — samples: true
- [x] `x1` (int) — samples: 74000000, 30000000, -2000000
- [x] `x2` (int) — samples: 85000000, 44000000, 2000000
- [x] `y1` (int) — samples: 15000000, 4000000, -1000000
- [x] `y2` (int) — samples: 18000000, 10000000, 1000000

---

## Sch:Wire (36 JSON properties, found in 8 files)

Model class: `SchWire` (19 properties)
DTO class: `SchWireDto` (26 properties)

- [x] `areaColor` (int) — samples: 12632256
- [x] `autoWire` (bool) — samples: false
- [x] `color` (int) — samples: 8388608
- [x] `dimmed` (bool) — samples: false
- [x] `disabled` (bool) — samples: false
- [x] `graphicallyLocked` (bool) — samples: false
- [x] `isSolid` (bool) — samples: true
- [x] `lineStyle` (int) — samples: 0
- [x] `lineWidth` (int) — samples: 1
- [x] `location_x` (int) — samples: 41000000, 42000000, 53000000
- [x] `location_y` (int) — samples: 43000000, 40000000, 42000000
- [x] `ownerPartDisplayMode` (int) — samples: 0
- [x] `ownerPartId` (int) — samples: -1
- [x] `transparent` (bool) — samples: false
- [x] `underlineColor` (int) — samples: 0
- [x] `uniqueId` (string) — samples: "BBPUTDNV", "PJZXCDMP", "LNNGNLUB"
- [x] `vertexCount` (int) — samples: 3, 2, 4
- [x] `vertices` (array) — samples: [3 items], [2 items], [4 items]
- [x] `x` (int) — samples: 41000000, 42000000, 53000000
- [x] `x1` (int) — samples: 0
- [x] `y` (int) — samples: 43000000, 40000000, 42000000
- [x] `y1` (int) — samples: 0

---

# Coverage Summary by Type

| Type | Total Props | Implemented | Partial | Missing | Coverage |
|------|------------|-------------|---------|---------|----------|
| Pcb:Arc | 91 | 40 | 0 | 0 | 44% |
| Pcb:Component | 121 | 69 | 0 | 0 | 57% |
| Pcb:ComponentBody | 105 | 48 | 0 | 2 | 46% |
| Pcb:EmbeddedBoard | 111 | 23 | 0 | 30 | 21% |
| Pcb:Fill | 93 | 37 | 0 | 0 | 40% |
| Pcb:Net | 1 | 1 | 0 | 0 | 100% |
| Pcb:Pad | 141 | 82 | 0 | 0 | 58% |
| Pcb:Polygon | 90 | 64 | 0 | 1 | 71% |
| Pcb:Region | 92 | 41 | 0 | 0 | 45% |
| Pcb:Text | 142 | 86 | 0 | 0 | 61% |
| Pcb:Track | 93 | 35 | 0 | 0 | 38% |
| Pcb:Via | 65 | 44 | 0 | 0 | 68% |
| Sch:Arc | 29 | 16 | 0 | 0 | 55% |
| Sch:Bezier | 13 | 11 | 0 | 0 | 85% |
| Sch:Blanket | 30 | 18 | 0 | 0 | 60% |
| Sch:Bus | 6 | 6 | 0 | 0 | 100% |
| Sch:BusEntry | 6 | 6 | 0 | 0 | 100% |
| Sch:Component | 85 | 70 | 0 | 0 | 82% |
| Sch:Designator | 50 | 35 | 0 | 0 | 70% |
| Sch:Ellipse | 17 | 15 | 0 | 0 | 88% |
| Sch:EllipticalArc | 31 | 18 | 0 | 0 | 58% |
| Sch:Image | 33 | 21 | 0 | 0 | 64% |
| Sch:Junction | 5 | 5 | 0 | 0 | 100% |
| Sch:Label | 33 | 17 | 0 | 0 | 52% |
| Sch:Line | 16 | 14 | 0 | 0 | 88% |
| Sch:NetLabel | 33 | 17 | 0 | 0 | 52% |
| Sch:NoERC | 26 | 14 | 0 | 0 | 54% |
| Sch:Parameter | 45 | 29 | 0 | 0 | 64% |
| Sch:ParameterSet | 27 | 15 | 0 | 0 | 56% |
| Sch:Pie | 17 | 15 | 0 | 0 | 88% |
| Sch:Pin | 62 | 50 | 0 | 0 | 81% |
| Sch:Polygon | 29 | 16 | 0 | 0 | 55% |
| Sch:Polyline | 33 | 20 | 0 | 0 | 61% |
| Sch:Port | 41 | 28 | 0 | 0 | 68% |
| Sch:PowerObject | 8 | 8 | 0 | 0 | 100% |
| Sch:PowerPort | 36 | 20 | 0 | 0 | 56% |
| Sch:Rectangle | 30 | 18 | 0 | 0 | 60% |
| Sch:RoundRectangle | 20 | 18 | 0 | 0 | 90% |
| Sch:SheetEntry | 37 | 23 | 0 | 0 | 62% |
| Sch:SheetSymbol | 40 | 28 | 0 | 0 | 70% |
| Sch:TextFrame | 40 | 26 | 0 | 0 | 65% |
| Sch:Wire | 36 | 22 | 0 | 0 | 61% |

---

# Grand Summary

| Metric | Count |
|--------|-------|
| Total JSON properties | 2059 |
| Fully implemented [x] | 1189 |
| Partially implemented [~] | 0 |
| **NOT implemented [ ]** | **33** |
| **Coverage** | **57.7%** |

