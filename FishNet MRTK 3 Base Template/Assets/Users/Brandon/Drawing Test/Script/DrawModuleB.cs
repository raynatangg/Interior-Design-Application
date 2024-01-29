using FishNet.Object;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

#region Classes
public class LocalLineDrawInfo {
    public LinePrefabB LineReference;
    public Vector3 PreviousPosition;

    public int ServerIndex;
    public bool FetchedServerIndex;
    public bool AbleToDraw;
}

public class InitialisedLinesBeforeServerUpdate {
    public uint ServerTicks;
    public Vector3 Position;
    public Quaternion Rotation;
    public string InputSourceName;
    public Color LineColour;
}

public class UpdatedLinePointsBeforeServerUpdate {
    public uint ServerTicks;
    public Vector3 Position;
}

public class StoppedLinesBeforeServerUpdate {
    public uint ServerTicks;
    public Vector3 Position;
}

public class LineInfo {
    public Vector3 Position;
    public Quaternion Rotation;
    public List<Vector3> Points;
    public Color LineColour;
    public bool FinishedDrawing;
}
#endregion

public class DrawModuleB : NetworkBehaviour
{
    [SerializeField] PlayerScript player;

    [Header("Draw Setting")]
    [SerializeField] GameObject linePrefab;

    //    NOTE: Client Related
    private Dictionary<string, LocalLineDrawInfo> lineRenderersDrawing = new Dictionary<string, LocalLineDrawInfo>();
    private Dictionary<int, LinePrefabB> ownLinesFinishedDrawing = new Dictionary<int, LinePrefabB>();
    private Dictionary<int, LinePrefabB> linesDrawnByOthers = new Dictionary<int, LinePrefabB>();
    private bool syncedLatestLineValues = false;
    private float cooldownAfterDrawEnds = 0.5f;

    //    NOTE: For Client Local Syncing before Server Update
    private Dictionary<int, InitialisedLinesBeforeServerUpdate> initialisedLinesBeforeServerUpdate = new Dictionary<int, InitialisedLinesBeforeServerUpdate>();
    private Dictionary<int, List<UpdatedLinePointsBeforeServerUpdate>> updatedLinesBeforeServerUpdate = new Dictionary<int, List<UpdatedLinePointsBeforeServerUpdate>>();
    private Dictionary<int, StoppedLinesBeforeServerUpdate> stoppedLinesBeforeServerUpdate = new Dictionary<int, StoppedLinesBeforeServerUpdate>();

    //    NOTE: Server Related
    private Dictionary<int, LineInfo> lineInfos = new Dictionary<int, LineInfo>();
    private int latestIndex = 0;
    private Dictionary<string, int> linesBeingDrawn = new Dictionary<string, int>();


}
