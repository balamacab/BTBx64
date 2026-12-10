// Public source-only scene contract, read-only revision 21.
// Compile as unsigned GamingFer.BTB.Scene.dll v0.0.0.0, x64 CLR2.
// No native BTB types cross this contract. DTOs are detached, caller-owned.
using System;
using System.Reflection;
[assembly:AssemblyVersion("0.0.0.0")]
namespace GamingFer.BTB.Scene {
 [Flags] public enum SceneCapabilities {None=0,Project=1,RoadNodes=2,LogicalTerrain=4,BackgroundImages=8,RoadSplines=16,RoadControlPoints=32,RoadProfiles=64,RoadWidthCamber=128,Objects=256,SObjects=512,Walls=1024,XPackCatalog=2048,XPackAssets=4096,PointClouds=8192,PointCloudPoints=16384,Cameras=32768,Drivelines=65536,StoredWaypoints=131072,RaceDefinitions=262144,WaypointDetails=524288,ObjectGroups=1048576,ObjectTemplates=2097152,SObjectDefinitions=4194304,SectionalTextureCharts=8388608,ObjectHierarchyCache=16777216,SObjectMeshCache=33554432,RaceTransforms=67108864,Pacenotes=134217728,AssetDefinitions=268435456,TerrainFaceSettings=536870912,ProjectSettings=1073741824,StoredRoadDetails=unchecked((int)0x80000000)}
 // Native configured line type; sampling semantics remain those of the host.
 public enum RoadLineMode {Unspecified=0,Straight=1,Bezier=2,Cardinal=3}
 public enum SceneStatus {Ok=0,NoProject=1,NotReady=2,LimitExceeded=3,InvalidData=4,WrongThread=5,Unavailable=6}
 public struct Vec3 {
  public double X,Y,Z;
  public Vec3(double x,double y,double z){X=x;Y=y;Z=z;}
 }
 public sealed class CaptureOptions {
  public SceneCapabilities Include=SceneCapabilities.Project|SceneCapabilities.RoadNodes|SceneCapabilities.LogicalTerrain|SceneCapabilities.BackgroundImages;
  public int MaxRecords=100000;
  // Uniform native segment parameter intervals; not uniform metres. Opt-in only.
  public int SplineIntervalsPerSegment=16;
  // One cloud/category page, only with PointCloudPoints.
  public int CloudIndex=0,CloudMaxPoints=10000,CloudMaxNodes=100000;
  public long CloudOffset=0;
  public PointCloudCategory CloudCategory=PointCloudCategory.Road;
 }
 public sealed class SceneResult {
  public SceneStatus Status;public string Message;public SceneSnapshot Snapshot;
 }
 public sealed class SceneSnapshot {
  public string CaptureId,ProjectId,ProjectName;
  public string CoordinateConvention,HorizontalCrs,VerticalDatum;
  public SceneCapabilities Included;
  public RoadSnapshot[] Roads;
  public AnchorSnapshot[] Anchors;
  public TerrainAreaSnapshot[] Terrain;
  public BackgroundSnapshot[] Backgrounds;
  public ObjectInstanceSnapshot[] Objects;
  public SObjectInstanceSnapshot[] SObjects;
  public ObjectGroupSnapshot[] Groups;
  public ObjectTemplateSnapshot[] ObjectTemplates;
  public WallSnapshot[] Walls;
  public XPackSnapshot[] XPacks;
  public PointCloudState CloudState;
  public PointCloudSnapshot[] Clouds;
  public PointCloudPage CloudPage;
  public CameraSnapshot[] Cameras;
  public DrivelineSnapshot Driveline;
  public ProjectSettingsSnapshot Settings;
  public TextureDefinitionSnapshot[] ProjectTextures;
 }
 public sealed class RoadSnapshot {
  public string Id,Name;public bool Driveable,Visible,Closed,RequiresRecalculation;
  public NodeSnapshot[] Nodes;
  public SplineSegmentSnapshot[] SplineSegments;
  public RoadWidthDefinition[] Widths;
  public RoadCamberDefinition[] Cambers;
  public RoadProfileSnapshot[] Profiles; // Empty unless requested.
  public RoadDetailsSnapshot Details;
  public RoadLineMode LineMode; // Only populated with RoadControlPoints.
 }
 // Points sampled from native spline, not rendered road surface.
 public sealed class SplineSegmentSnapshot {
  public string StartNodeId,EndNodeId;
  public int SegmentIndex;
  public SplineSample[] Samples;
 }
 public struct SplineSample {
  public float Parameter;
  public Vec3 Position;
 }
 public sealed class NodeSnapshot {
  public string Id;public Vec3 Position;public bool Selected,Visible;
  public BezierControlSnapshot BezierControls; // Null for non-Bezier or non-requested.
 }
 public sealed class BezierControlSnapshot {
  // Local XYZ metre offsets relative to the owning node, not absolute points.
  public Vec3 EntryOffset,ExitOffset;
 }
 // Configured native surface modifier, not an interpolated/rendered cross section.
 public sealed class RoadProfileSnapshot {
  public string Id;
  public int NativeSurfaceIndex,NativeNodeIndex;
  public float NativePercentage;
  public bool SetsShape,SetsMaterial;
  public RoadProfilePoint[] Points;
  public RoadMaterialSpan[] MaterialSpans;
 }
 public struct RoadProfilePoint {
  // Raw native profile Vector4. Not a world XYZ position; W and units not inferred.
  public float X,Y,Z,W,GroundedPercentage;
  public bool Grounded,Selected;
  public Vec3 NativeRandomness;
 }
 public sealed class RoadMaterialSpan {
  // Native endpoint indices; not resolved to rendered triangles or inherited shapes.
  public int StartPoint,EndPoint;
  public string PrimaryMaterialPath,SecondaryMaterialPath,BlendMode;
 }
 // Configured modifiers, not sampled/interpolated geometry.
 public sealed class RoadWidthDefinition {
  public string Id;
  public int NativeIndex,NativeNodeIndex;
  public float NativePercentage,WidthMultiplier;
  public bool Selected;
 }
 public sealed class RoadCamberDefinition {
  public string Id;
  public int NativeIndex,NativeNodeIndex;
  public float NativePercentage,AngleDegrees,AngleRadians;
  public bool Selected;
 }
 public sealed class AnchorSnapshot {
  public string Id,RoadId;public int NativeTrackIndex;
  public bool IsFreeTerrain,PositionValid,Selected,Visible;
  public Vec3 Position;
 }
 public sealed class TerrainAreaSnapshot {
  public string Id,Name;public bool Selected,Visible,RequiresCalculation,Driveable,Renderable,Collisions;
  public TerrainFaceSnapshot[] Faces;
 }
 public sealed class TerrainFaceSnapshot {
  public string Id,PrimaryMaterialPath,SecondaryMaterialPath,BackgroundId,BlendMode;
  public string[] AnchorIds;
  public int NativeTrackIndex;public bool Selected,Visible,HasRoadLink;
  public float[] BlendWeights;
  public TerrainFaceSettingsSnapshot Settings;
 }
 public sealed class BackgroundSnapshot {
  public string Id,AssetPath;public bool Visible,HasPlane;
  public Vec3 TopLeft,TopRight,BottomLeft,BottomRight;
 }
 // Stored instance data; planted position can be stale. No mesh or hierarchy expansion.
 public sealed class ObjectInstanceSnapshot {
  public string Id,AssetPath;
  public int NativeAssetIndex,NativeInstanceIndex,NativeGroupId;
  public Vec3 PositionUnplanted,PositionPlanted,NativeRotation,Scale;
  public bool Planted,Visible,Selected,RequiresCalculation,Driveable,Collisions,Moveable,Render;
  public ObjectHierarchyCacheSnapshot HierarchyCache;
 }
 public sealed class SObjectInstanceSnapshot {
  public string Id,Name,AssetPath;
  public int NativeIndex;
  public bool Selected,Closed,RequiresCalculation;
  public NodeSnapshot[] Nodes;
  public SObjectDefinitionSnapshot Definition;
  public SObjectMeshCacheSnapshot MeshCache;
 }
 public sealed class WallSnapshot {
  public string Id,Name;
  public int NativeIndex;
  public bool Selected,Closed,RequiresCalculation,Grounded,IsTreeWall,Driveable,Collisions,Renderable;
  public float CachedLength,LODIn,LODOut;
  public NodeSnapshot[] Nodes;
  public RoadProfileSnapshot[] Profiles;
 }
 public sealed class XPackSnapshot {
  public string Id,Name,Author,Date,Description;
  public int NativeIndex,ObjectCount,SObjectCount,MaterialCount,TextureCount,CrossSectionCount;
  public bool Used,FlaggedForRemoval;
  public XPackAssetSnapshot[] Assets; // Empty unless XPackAssets requested.
 }
 public enum XPackAssetKind {Object=1,SObject=2,Material=3,Texture=4,CrossSection=5}
 public sealed class XPackAssetSnapshot {
  public string Id,AssetPath,Description,Tags;
  public XPackAssetKind Kind;
  public int NativeIndex;
  public bool? IsComplexObject,ForRoad;
  public MaterialDefinitionSnapshot Material;
  public TextureDefinitionSnapshot Texture;
  public ObjectGeometrySnapshot ObjectGeometry;
  public CrossSectionDefinitionSnapshot CrossSection;
  public SObjectAssetDefinitionSnapshot SObjectDefinition;
 }
 public enum PointCloudCategory {Road=1,Ground=2,Tree=4,Wall=8,Building=16,Other=32}
 public sealed class PointCloudState {
  // Native cached counts, not recomputed by capture.
  public int CachedTotal,CachedVisible,CachedSelected,CachedHidden,NativeVisibleMaterialMask;
 }
 public sealed class PointCloudSnapshot {
  public string Id,SourceFilename;
  public int NativeIndex,NativeSetId,SolidArgb,AvailableCategoryMask;
  public bool Visible,Selected;
 }
 public struct CloudPointSnapshot {
  public Vec3 NativePosition;
  public float Signal;
  public int Argb,NativeStatus;
 }
 public sealed class PointCloudPage {
  public string CloudId;
  public PointCloudCategory Category;
  public long Offset,NextOffset;
  public bool HasMore;
  public int VisitedNodes;
  public CloudPointSnapshot[] Points;
 }
 public sealed class CameraSnapshot {
  public string Id,Name;
  public int NativeIndex,NativeType,NativeGroup;
  public bool Selected,MovesAlongPath,AlternativeActivationLocation,ClosedPath;
  public Vec3 Position,Direction,ActivationLocation,TrackingPositionOffset;
  public float ActivationRadius,MovementRate,TrackingRate,Roll,FovX,FovY,ClipX,ClipY,LODMultiplier,MipmapLODBias;
  public NodeSnapshot[] Path;
 }
 public sealed class DrivelinePathSnapshot {
  public bool Closed;
  public NodeSnapshot[] Nodes;
 }
 public sealed class DrivelinePlacementSnapshot {
  public Vec3 Position;
  public float NativeYaw;
  public float[] CachedTransform;
 }
 public struct StoredWaypointSnapshot {
  public int NativeIndex,BranchId,Bitfields;
  public Vec3 Position,Normal,Perpendicular,Direction;
  public float NativePath,NativeGalpha,DistanceFromStartFinish;
  public float[] CachedTransform;
 }
 public sealed class DrivelineSnapshot {
  public int NumberOfTeams,CarsPerTeam,CachedTotalCars,GridColumns,TeleportColumns;
  public float FastlineWidth,FastlineDarkness,GridSpacing,GridStagger,TeleportSpacing,TeleportStagger;
  public DrivelinePathSnapshot Centerline,Fastline,Pitlane;
  public DrivelinePlacementSnapshot[] Grid,Garage,Pitstop,Teleport,Auxiliary;
  public StoredWaypointSnapshot[] Waypoints;
  public bool WaypointStoragePresent;
  public RaceDefinitionSnapshot Definitions;
  public WaypointDetailSnapshot[] WaypointDetails;
  public PacenoteSnapshot[] Pacenotes;
  public bool PacenoteStoragePresent;
 }
 public enum TimingGateKind {Start=1,Checkpoint1=2,Checkpoint2=3,Finish=4,End=5,PitIn=6,PitOut=7,Additional=8}
 public sealed class TimingGateSnapshot {
  public TimingGateKind Kind;
  public int NativeListIndex,NativePlacementStyle;
  public float PlacementDistance,PlacementPercentage,CachedDistanceFromStart,Left,Right,Top,Bottom;
  public float[] CachedTransform;
  public PacenoteCallSnapshot Call;
 }
 public sealed class CorridorSnapshot {
  public float BoundaryLeft,RoadLeft,RoadRight,BoundaryRight,CollisionLeft,CollisionRight;
  public bool CollisionEnabled;
  public float[] CachedTransform;
 }
 public sealed class NativeNodePlacement {
  public int NodeIndex;
  public float Percentage;
 }
 public sealed class RaceDefinitionSnapshot {
  public TimingGateSnapshot[] Gates;
  public CorridorSnapshot[] CenterlineCorridors,PitlaneCorridors;
  public bool CenterlineCorridorsLoop,PitlaneCorridorsLoop,GridAttached,TeleportAttached,GarageAttached,PitstopAttached,AuxiliaryAttached;
  public float GridSecondRowOffset,TeleportSecondRowOffset,GarageGapBetweenCars,GarageAttachedOffset,GarageAttachedAdditionalYaw,PitstopAttachedOffset;
  public NativeNodePlacement GridStart,TeleportStart,GarageStart,GarageEnd,PitstopStart,PitstopEnd,PitlaneFastlineStart,PitlaneFastlineEnd;
 }
 public sealed class WaypointDetailSnapshot {
  public int NativeIndex,PreviousId,NextId,BranchWaypointId,PathOfBranchWaypoint,Sector;
  public CorridorSnapshot Corridor;
 }
 public sealed class ObjectGroupSnapshot {
  public string Id,Name;
  public int NativeIndex;
  public bool Selected,Visible;
  public ObjectInstanceSnapshot[] Members;
  // Null if a member is not also present in the ordinary object snapshot.
  public string[] OrdinaryObjectIds;
 }
 public sealed class ObjectTemplateSnapshot {
  public int NativeAssetIndex;
  public string AssetPath;
  public HierarchyTemplateEntry[] Children;
 }
 public sealed class HierarchyTemplateEntry {
  public string AssetPath,Description;
  public Vec3 Translation,NativeRotation,Scale;
  public float ChanceBorn;
 }
 public sealed class SObjectDefinitionSnapshot {
  public PatternSnapshot Start,Middle,End;
  public SectionalScaleSnapshot SectionalScale;
 }
 public sealed class PatternSnapshot {
  public int NativeType;
  public PieceDefinitionSnapshot[] Pieces;
 }
 public sealed class PieceDefinitionSnapshot {
  public string AssetPath;
  public Vec3 Position,NativeRotation,Scale;
  public bool PreserveObjectOrigin,CanStretch,CurveWithLine;
  public int NativeGroundedType;
  public float SpacingBefore,SpacingAfter,IdealLength,UnsquishableLength;
 }
 public sealed class SectionalScaleSnapshot {
  public double AnchorY,AnchorZ;
  public bool AutoDensity,Identity;
  public SectionalScaleKey[] Keys;
  // Null if not requested; empty when requested and no stored overrides.
  public SectionalTextureChart[] TextureCharts;
 }
 public struct SectionalTextureChart {
  public string NativeKey;
  public double UX,UY,UZ,VX,VY,VZ;
 }
 public struct SectionalScaleKey {
  public double Station,Length,Width,Height,Density;
 }
 // Cached coefficients in native M11..M44 row order. No recomputation.
 public sealed class ObjectHierarchyCacheSnapshot {
  public float[] Transformation,Rotation,TranslationRotation;
  public HierarchyCacheEntry[] Children;
 }
 public sealed class HierarchyCacheEntry {
  public string Id,AssetPath;
  public int NativeAssetId;
  public float[] Transformation;
  public HierarchyCacheEntry[] Children;
 }
 public sealed class SObjectMeshCacheSnapshot {
  public bool HasCachedSummaries,Uses32BitIndices;
  public SObjectMeshSummary[] Summaries;
 }
 public sealed class SObjectMeshSummary {
  public int VertexCount,FaceCount;
  public bool HasMaterialBlend;
  public string PrimaryMaterialPath,SecondaryMaterialPath;
  public int NativeBlendType;
 }
 public sealed class PacenoteCallSnapshot {
  public string Name,NativeType,Filename,RbrType;
 }
 public sealed class PacenoteSnapshot {
  public string Id;
  public int NativeIndex,NodeIndex,NativeVariation;
  public float Percentage;
  public bool HasObsoleteSegment;
  public Vec3 CachedPosition;
  public float[] CachedTransform;
  public PacenoteCallSnapshot Call;
 }
 public enum SpatialQueryKind {NearestRoadNode=1,NearestSampledCenterline=2,FreeTerrainDownwardRay=3}
 public sealed class SpatialQueryOptions {
  public SpatialQueryKind Kind=SpatialQueryKind.NearestRoadNode;
  public Vec3 Origin;
  public double MaxDistance=1000;
  public int MaxRecords=100000,SplineIntervalsPerSegment=16;
 }
 public sealed class SpatialQueryResult {
  public SceneStatus Status;
  public string Message,ProjectId,CaptureId;
  public bool Found;
  public SpatialHit Hit;
  public int CandidatesTested,ExcludedRoadLinkedFaces,ExcludedDegenerateFaces;
 }
 public sealed class SpatialHit {
  public string ParentId,EntityId;
  public int NativeParentIndex,NativePrimitiveIndex,SampleIntervalIndex;
  public Vec3 Position;
  public double Distance,ApproximateSplineParameter;
 }
 // Optional extension of the same btb.scene service; discover by interface cast.
 public interface ISpatialSceneV1 {
  SpatialQueryResult Query(SpatialQueryOptions options);
 }
 public enum EditPlanStatus {Valid=0,Conflict=1,InvalidData=2,WrongThread=3,NoProject=4,NotReady=5}
 public sealed class RoadRenameTarget {
  public EditPlanStatus Status;
  public string Message,Token,CurrentName;
  public int NativeRoadIndex;
 }
 public sealed class RoadRenamePlan {
  public string Token,ProposedName;
 }
 public sealed class RoadRenamePreflight {
  public EditPlanStatus Status;
  public string Message,CurrentName,ProposedName;
  public bool WouldChange;
 }
 // Read-only preflight. No commit, mutation, undo or permission to apply.
 public interface IEditPreflightSceneV1 {
  RoadRenameTarget ObserveRoadRenameTarget(int nativeRoadIndex);
  RoadRenamePreflight CheckRoadRename(RoadRenamePlan plan);
 }
 public struct Vec2 {public double X,Y;public Vec2(double x,double y){X=x;Y=y;}}
 public sealed class ProjectSettingsSnapshot {
  public string XmlVersion,RFactorTrackName,RFactorVenueName,RacerTrackName,RacerTrackFolder,RbrTrackFolder,RbrTrackDescription;
  public int NativeRFactorOffsetType,NativeRbrTyreChoice;
  public bool CreateRFactorFolder,OverwriteAiw,OverwriteCam,OverwriteGdb,OverwriteScn,OverwriteTdf,ObsoleteDisableRbrInstancing;
 }
 public sealed class TerrainFaceSettingsSnapshot {
  public float[] StoredPrimaryUv;
  public byte NativeNormalMode;
  public float NativeNormalAngle,PointsAttachedToTrack;
  public int NativeLeftOrRight,AttributeId,CachedVertexCount,CachedFaceCount,TrackAnchorCount,TerrainAnchorCount;
  public bool FlipVerts,FlipVertsCalculationRequired;
 }
 public sealed class TextureMapSnapshot {
  public string AssetPath,BackgroundAssetPath;
  public int NativeTextureId;
  public bool FromOtherXPack,UseBackgroundImage,ForceGlobalMapping,HasCoordinates;
  public float MipBias,NativeAngle;
  public Vec2 Scale,Offset,DeltaAcross,DeltaAlong;
  public int NativeFlipHorizontal,NativeFlipVertical;
 }
 public sealed class MaterialDefinitionSnapshot {
  public string Description,RFactorName,RFactorUniqueName;
  public int NativeMaterialId,NativeShaderType,NativeTransparencyType,NativeAnimationType,NativeRacerSurface,SpecularArgb,EmissiveArgb,ChromaArgb;
  public float PerMeterCoverage,SpecularPower;
  public bool DoubleSided,UpNormals,KeepRFactorName,Used,UserCreated,XPackMaterial,UsesBump,UsesSpec,UsesMulti,UsesAdd,UsesLerp;
  public TextureMapSnapshot Diffuse,Bump,Specular,Multi,Add;
  public bool? ShowInTerrain,ShowInTracks,ShowInWalls;
  public bool HasAnimationData;
  public int AnimationMethod,AnimationTextureCount;
  public float AnimationRate;
  public string AnimationSequence;
 }
 public sealed class TextureDefinitionSnapshot {
  public string AssetPath,InGamePath;
  public bool InUse;
  public int CachedWidth,CachedHeight,CachedMipLevels;
 }
 public sealed class ObjectGeometrySnapshot {
  public bool HasBounds,HasPolygonLists;
  public Vec3 StoredMin,StoredMax;
  public ObjectPolygonListSnapshot[] PolygonLists;
 }
 public sealed class ObjectPolygonListSnapshot {
  public string PrimaryMaterialPath,SecondaryMaterialPath;
  public int NativeAttributeId,NativeSmoothingMethod;
  public int[] NativePolyIds;
  public ObjectVertexSnapshot[] Vertices;
 }
 public struct ObjectVertexSnapshot {
  public Vec3 Position,Normal,Tangent,Binormal;
  public Vec2 UV0,UV1;
  public float Alpha;
 }
 public sealed class CrossSectionDefinitionSnapshot {
  public RoadProfilePoint[] Points;
  public RoadMaterialSpan[] MaterialSpans;
 }
 public sealed class RoadDetailsSnapshot {
  public bool Active,Renderable,Collisions,ReceiveLighting,ShadowReceiver,BtbGround;
  public float NativeLatitude,NativeLongitude,HeightAdjustment;
  public int NativePanelSpacingType;
  public StoredRoadSurfaceSnapshot[] MaterialSurfaces;
 }
 public sealed class StoredRoadSurfaceSnapshot {
  public int NativeSurfaceId,AttributeCount;
  public string Name;
  public float CachedLength,CachedMeshLength;
  public bool DistanceRecalcRequired,Visible;
  public StoredRoadRowSnapshot[] Rows;
 }
 public struct StoredRoadRowSnapshot {
  public Vec3 LeftSide,RightSide;
  public float NativeNodeAndPercentage,Pitch,Roll,Yaw;
 }
 public sealed class SObjectAssetDefinitionSnapshot {
  public PatternSnapshot Start,Middle,End;
  public bool ContinuousUVMapping,PreserveLongitudinalDimensions,Grounded,Driveable,Collisions,Render,Moveable,AlwaysRender,ReceiveLighting,ShadowReceiver;
  public float LODIn,LODOut,IdealLength,SquishableLength,UnsquishableLength;
 }
 public interface ISceneV1 {
  SceneCapabilities GetCapabilities();
  SceneResult Capture(CaptureOptions options);
 }
}
