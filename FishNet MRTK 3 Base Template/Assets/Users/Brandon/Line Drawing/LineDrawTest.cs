//using FishNet;
//using FishNet.Connection;
//using FishNet.Managing.Timing;
//using FishNet.Object;
//using FishNet.Object.Synchronizing;
//using MixedReality.Toolkit;
//using MixedReality.Toolkit.Input;
//using MixedReality.Toolkit.Subsystems;
////using Microsoft.MixedReality.Toolkit.Input;
////using Microsoft.MixedReality.Toolkit.UI;
////using Microsoft.MixedReality.Toolkit.UI.BoundsControl;
////using Microsoft.MixedReality.Toolkit.Utilities;
//using System.Collections;
//using System.Collections.Generic;
//using System.Linq;
//using UnityEngine;
//using UnityEngine.XR.Interaction.Toolkit.AR;

//// NOTE: Currently assuming that:
//// 1) users can draw with 2 hands.
//// 2) each hand can only be drawing 1 line at a time
//// 3) parent for anchor is received from 'AnchorContentController.Instance.containerGameObject'
//// 4) Using 'eventData.InputSource.SourceName' to figure out whether it's from left/right hand.
//public class LineDrawTest : NetworkBehaviour
//{
//    [Header("Draw Settings")]
//    [SerializeField] private GameObject linePrefab = null;
//    [SerializeField] private float distanceBeforeAddingLinePoint = 0.5f;
//    [SerializeField] private bool addLinePadding = true;

//    [Header("Gesture Settings")]
//    [SerializeField] [Range(0,1)] private float pinchTreshold = 0.7f;

//    [Header("Line Settings")]
//    [SerializeField] private Color lineColour = Color.white;
//    [SerializeField] private float lineWidth = 0.015f;

//    // NOTE: Client Related
//    private Dictionary<string, LocalLineDrawInfo> lineRenderersDrawing = new Dictionary<string, LocalLineDrawInfo>();
//    private Dictionary<int, LineReferences> ownLinesFinishedDrawing = new Dictionary<int, LineReferences>();
//    private Dictionary<int, LineReferences> linesDrawnByOthers = new Dictionary<int, LineReferences>();
//    private bool syncedLatestLineValues = false;
//    private float cooldownAfterDrawEnds = 0.5f;

//    // NOTE: For Client Local Syncing before Server Update
//    private Dictionary<int, InitialisedLinesBeforeServerUpdate> initialisedLinesBeforeServerUpdate = new Dictionary<int, InitialisedLinesBeforeServerUpdate>();
//    private Dictionary<int, List<UpdatedLinePointsBeforeServerUpdate>> updatedLinesBeforeServerUpdate = new Dictionary<int, List<UpdatedLinePointsBeforeServerUpdate>>();
//    private Dictionary<int, StoppedLinesBeforeServerUpdate> stoppedLinesBeforeServerUpdate = new Dictionary<int, StoppedLinesBeforeServerUpdate>();

//    // NOTE: Server Related
//    private Dictionary<int, LineInfo> lineInfos = new Dictionary<int, LineInfo>();
//    private int latestIndex = 0;
//    private Dictionary<string, int> linesBeingDrawn = new Dictionary<string, int>();

//    public static LineDrawTest Instance;

//    // NOTE: Currently all code is due for local coordinate ONLY. Global coordinates not implemented due to lack of time & not required.
//    private static bool USE_LOCAL_COORDINATES = true;

//    private bool drawingEnabled = false;
//    public bool DrawingEnabled { 
//        get { 
//            return drawingEnabled; 
//        } 
//        set { 
//            drawingEnabled = value; 

//            DrawPointer.Instance.EnableDrawPointer(value);
//        } 
//    }

//    private bool showBounds = false;
//    public bool ShowBounds
//    {
//        get
//        {
//            return showBounds;
//        }
//        set
//        {
//            showBounds = value;
//            UpdateBounds(value);
//        }
//    }

//    private WaitForEndOfFrame endFrameWait = new WaitForEndOfFrame();

//    #region MonoBehaviour Callbacks
//    private void Awake()
//    {
//        if (Instance == null)
//            Instance = this;

//        ColourPaletteController.Instance.Initialise();
//    }

//    private void FixedUpdate()
//    {
//        DrawCheckGesture();
//    }
//    #endregion

//    // NOTE: Reference: https://localjoost.github.io/Basic-hand-gesture-recognition-with-MRTK-on-HoloLens-2/
//    #region Gesture Implementation
//    private bool IsPinching(Handedness trackedHand)
//    {
//        if (HandJointUtils.TryGetJointPose(TrackedHandJoint.IndexTip, trackedHand, out var indexPose) && 
//            HandJointUtils.TryGetJointPose(TrackedHandJoint.ThumbTip, trackedHand, out var thumbPose))
//        {
//            return HandPoseUtils.CalculateIndexPinch(trackedHand) > pinchTreshold;
//        }
//        else
//            return false;
//    }
//    #endregion

//    #region NetworkBehaviour Callbacks
//    public override void OnStartClient()
//    {
//        base.OnStartClient();

//        ServerSyncToLatestLineValues();
//    }

//    public override void OnDespawnServer(NetworkConnection connection)
//    {
//        base.OnDespawnServer(connection);
//        TargetForceStopDrawing(connection);
//    }

//    public override void OnStopServer()
//    {
//        base.OnStopServer();

//        RemoveAllServerLineData();
//    }

//    public override void OnStopClient()
//    {
//        base.OnStopClient();

//        lineRenderersDrawing.Clear();
//        ownLinesFinishedDrawing.Clear();
//        linesDrawnByOthers.Clear();

//        initialisedLinesBeforeServerUpdate.Clear();
//        updatedLinesBeforeServerUpdate.Clear();
//        stoppedLinesBeforeServerUpdate.Clear();

//        indexesReadyToBeDeleted.Clear();

//        syncedLatestLineValues = false;
//    }
//    #endregion

//    #region Offline Draw
//    private void DrawCheckGesture()
//    {
//        if (DrawingEnabled && syncedLatestLineValues)
//        {
//            UpdateLineRenderersDrawingState();
//        }
//    }

//    private void UpdateLineRenderersDrawingState()
//    {
//        UpdateHandDrawingState(Handedness.Left);
//        UpdateHandDrawingState(Handedness.Right);
//    }

//    private void UpdateHandDrawingState(Handedness handedness)
//    {
//        string handednessKey = handedness.ToString();

//        if (IsPinching(handedness))
//        {
//            if (lineRenderersDrawing.ContainsKey(handednessKey))
//            {
//                bool handTracked = HandJointUtils.TryGetJointPose(TrackedHandJoint.IndexTip, handedness, out var indexPose) &&
//                 HandJointUtils.TryGetJointPose(TrackedHandJoint.ThumbTip, handedness, out var thumbPose);

//                if (!handTracked)
//                {
//                    if (lineRenderersDrawing[handednessKey].AbleToDraw)
//                        EndDrawUnitGesture(handednessKey);

//                    return;
//                }
                 
//                Vector3 posePosition;

//                if (USE_LOCAL_COORDINATES)
//                    posePosition = lineRenderersDrawing[handednessKey].LineReference.transform.InverseTransformPoint(indexPose.Position);
//                else
//                    posePosition = indexPose.Position;

//                if (Vector3.SqrMagnitude(posePosition - lineRenderersDrawing[handednessKey].PreviousPosition) >= Mathf.Pow(distanceBeforeAddingLinePoint, 2))
//                {
//                    lineRenderersDrawing[handednessKey].PreviousPosition = posePosition;
//                    UpdateDrawUnitGesture(handednessKey);
//                }
//            }
//            else
//            {
//                StartDrawUnitGesture(handednessKey);
//            }
//        }
//        else
//        {
//            if (lineRenderersDrawing.ContainsKey(handednessKey))
//            {
//                if (lineRenderersDrawing[handednessKey].AbleToDraw)
//                    EndDrawUnitGesture(handednessKey);
//            }
//        }
//    }

//    private void StartDrawUnitGesture(string inputSourceName)
//    {
//        Handedness handedness = FetchHandednessFromKey(inputSourceName);
//        HandJointUtils.TryGetJointPose(TrackedHandJoint.IndexTip, handedness, out var indexPose);

//        LineReferences newLineReferences = SpawnLine(indexPose.Position, indexPose.Rotation, lineColour, true, true);
//        Vector3 initialPosition = USE_LOCAL_COORDINATES ? Vector3.zero : indexPose.Position;

//        lineRenderersDrawing.Add(inputSourceName, new LocalLineDrawInfo()
//        {
//            PreviousPosition = initialPosition,
//            LineReference = newLineReferences,
//            FetchedServerIndex = false,
//            AbleToDraw = true
//        });

//        LocalLineDrawInfo localLineDrawInfo = lineRenderersDrawing[inputSourceName];

//        Vector3 positionToSend = (USE_LOCAL_COORDINATES) ? localLineDrawInfo.LineReference.transform.localPosition :
//            indexPose.Position;

//        Quaternion rotationToSend = (USE_LOCAL_COORDINATES) ? localLineDrawInfo.LineReference.transform.localRotation :
//            indexPose.Rotation;

//        ServerStartDraw(positionToSend, rotationToSend, inputSourceName, lineColour);
//    }

//    private void UpdateDrawUnitGesture(string inputSourceName)
//    {
//        if (!lineRenderersDrawing.ContainsKey(inputSourceName))
//        {
//            Debug.LogWarning($"{inputSourceName} didn't initialise, ignoring this call");
//            return;
//        }
//        else
//        {
//            if (!lineRenderersDrawing[inputSourceName].AbleToDraw)
//                return;
//        }

//        Handedness handedness = FetchHandednessFromKey(inputSourceName);
//        bool handTracked = HandJointUtils.TryGetJointPose(TrackedHandJoint.IndexTip, handedness, out var indexPose) &&
//            HandJointUtils.TryGetJointPose(TrackedHandJoint.ThumbTip, handedness, out var thumbPose);

//        if (!handTracked)
//            return;

//        // NOTE: Calculates the local coordinates based off the parent
//        Vector3 posePosition;

//        if (USE_LOCAL_COORDINATES)
//            posePosition = lineRenderersDrawing[inputSourceName].LineReference.transform.InverseTransformPoint(indexPose.Position);
//        else
//            posePosition = indexPose.Position;

//        LineRenderer currentLine = lineRenderersDrawing[inputSourceName].LineReference.Line;
//        currentLine.positionCount += 1;
//        currentLine.SetPosition(currentLine.positionCount - 1, posePosition);
//        ServerUpdateDraw(posePosition, inputSourceName);
//    }

//    private void EndDrawUnitGesture(string inputSourceName)
//    {
//        if (!lineRenderersDrawing.ContainsKey(inputSourceName))
//        {
//            Debug.LogWarning($"{inputSourceName} didn't initialise, ignoring this call");
//            return;
//        }
//        else
//        {
//            if (!lineRenderersDrawing[inputSourceName].AbleToDraw)
//                return;
//        }

//        LocalLineDrawInfo localLineDrawInfo = lineRenderersDrawing[inputSourceName];
//        LineRenderer currentLine = localLineDrawInfo.LineReference.Line;

//        Handedness handedness = FetchHandednessFromKey(inputSourceName);
//        bool handTracked = HandJointUtils.TryGetJointPose(TrackedHandJoint.IndexTip, handedness, out var indexPose) &&
//            HandJointUtils.TryGetJointPose(TrackedHandJoint.ThumbTip, handedness, out var thumbPose);

//        // NOTE: Calculates the local coordinates based off the parent
//        Vector3 posePosition;

//        if (handTracked)
//        {
//            if (USE_LOCAL_COORDINATES)
//                posePosition = lineRenderersDrawing[inputSourceName].LineReference.transform.InverseTransformPoint(indexPose.Position);
//            else
//                posePosition = indexPose.Position;
//        }
//        else // NOTE: Since hand is no longer tracked, simply take the previous line point as the last point to end on
//        {
//            Vector3 lastLinePosition = lineRenderersDrawing[inputSourceName].LineReference.Line.GetPosition(lineRenderersDrawing[inputSourceName].LineReference.Line.positionCount - 1);
//            if (USE_LOCAL_COORDINATES)
//                posePosition = lastLinePosition;
//            else
//                posePosition = lineRenderersDrawing[inputSourceName].LineReference.transform.TransformPoint(lastLinePosition);
//        }

//        currentLine.positionCount += 1;
//        currentLine.SetPosition(currentLine.positionCount - 1, posePosition);
//        StartCoroutine(RemoveLineRenderersDrawingKey(inputSourceName));

//        localLineDrawInfo.AbleToDraw = false;
//        ServerEndDraw(posePosition, inputSourceName);
//    }

//    private Handedness FetchHandednessFromKey(string key)
//    {
//        switch (key)
//        {
//            case "Left":
//                return Handedness.Left;

//            case "Right":
//                return Handedness.Right;

//            default:
//                Debug.LogWarning($"Value of: {key} fetched from Handedness Key, this shouldn't happen");
//                return Handedness.None;
//        }
//    }

//    private void CalculateBoundsAndFinishLineSetup(LineReferences line, int serverIndex)
//    {
//        LineRenderer lineRenderer = line.Line;

//        Vector3[] points = new Vector3[lineRenderer.positionCount];
//        lineRenderer.GetPositions(points);

//        Vector3 min = points[0];
//        Vector3 max = points[0];

//        for (int i = 1; i < points.Length; i++)
//        {
//            Vector3 point = points[i];
//            if (point.x < min.x)
//                min.x = point.x;
//            else if (point.x > max.x)
//                max.x = point.x;

//            if (point.y < min.y)
//                min.y = point.y;
//            else if (point.y > max.y)
//                max.y = point.y;

//            if (point.z < min.z)
//                min.z = point.z;
//            else if (point.z > max.z)
//                max.z = point.z;
//        }

//        if (addLinePadding)
//        {
//            Vector3 linePadding = new Vector3(lineWidth, lineWidth, lineWidth);
//            min -= linePadding;
//            max += linePadding;
//        }

//        Vector3 center = (max + min) / 2f;
//        Vector3 size = max - min;

//        if (!USE_LOCAL_COORDINATES)
//            center = center - line.transform.position;

//        //line.InitialiseBounds(center, size, delegate { TryDeleteLine(serverIndex); });
//    }

//    private LineReferences SpawnLine(Vector3 position, Quaternion rotation, Color lineColour, bool lineSpawnedBySelf, bool autoSetFirstPoint = false)
//    {
//        Transform parent = USE_LOCAL_COORDINATES ? AnchorContentController.Instance.containerGameObject.transform : null;
//        GameObject newLine = Instantiate(linePrefab, parent);

//        if (lineSpawnedBySelf)
//        {
//            newLine.transform.position = position;
//            newLine.transform.rotation = rotation;
//        }
//        else
//        {
//            if (USE_LOCAL_COORDINATES)
//            {
//                newLine.transform.localPosition = position;
//                newLine.transform.localRotation = rotation;
//            }
//            else
//            {
//                newLine.transform.position = position;
//                newLine.transform.rotation = rotation;
//            }
//        }

//        LineReferences lineReferences = newLine.GetComponent<LineReferences>();
//        LineRenderer newLineRenderer = lineReferences.Line;

//        newLineRenderer.useWorldSpace = !USE_LOCAL_COORDINATES;

//        newLineRenderer.SetWidth(lineWidth, lineWidth);
//        newLineRenderer.SetColors(lineColour, lineColour);

//        if (autoSetFirstPoint)
//        {
//            Vector3 initialPosition = USE_LOCAL_COORDINATES ? Vector3.zero : position;
//            newLineRenderer.positionCount = 0;
//            newLineRenderer.positionCount += 1;
//            newLineRenderer.SetPosition(newLineRenderer.positionCount - 1, initialPosition);
//        }

//        return lineReferences;
//    }

//    // NOTE: Necessary for the removal of key to be at end of frame, as FixedUpdate iterates through the list.
//    //       There will be times where the dictionary key is removed when FixedUpdate accesses it, causing an
//    //       exception. Waiting for end of frame resolves the above issue.
//    private IEnumerator RemoveLineRenderersDrawingKey(string inputSourceName)
//    {
//        if (lineRenderersDrawing.ContainsKey(inputSourceName))
//            yield return new WaitUntil(() => lineRenderersDrawing[inputSourceName].FetchedServerIndex == true);

//        yield return new WaitForSeconds(cooldownAfterDrawEnds);
//        yield return new WaitForFixedUpdate();

//        if (lineRenderersDrawing.ContainsKey(inputSourceName))
//        {
//            ownLinesFinishedDrawing.Add(lineRenderersDrawing[inputSourceName].ServerIndex, lineRenderersDrawing[inputSourceName].LineReference);

//            var index = lineRenderersDrawing[inputSourceName].ServerIndex;
//            if (indexesReadyToBeDeleted.Contains(index))
//            {
//                CalculateBoundsAndFinishLineSetup(ownLinesFinishedDrawing[index], index);
//                indexesReadyToBeDeleted.Remove(index);
//            }

//            // NOTE: True for abletoDraw may not be necessary
//            lineRenderersDrawing[inputSourceName].AbleToDraw = true;
//            lineRenderersDrawing.Remove(inputSourceName);
//        }
//        else
//            Debug.LogWarning($"Trying to remove key of {inputSourceName}, but isn't in the dictionary");
//    }

//    public void SetLineColour(Color lineColour)
//    {
//        this.lineColour = lineColour;
//    }

//    private void TryDeleteLine(int serverIndex)
//    {
//        if (HandMenuController.Instance.DeleteToggle.IsToggled)
//            ServerDeleteLine(serverIndex);
//    }

//    private void DeleteLine(LineReferences line)
//    {
//        // TODO: Implement proper destruction / object pooling
//        Destroy(line.gameObject);
//    }

//    public void DeleteAllLines()
//    {
//        ServerDeleteAllLines();
//    }

//    private void UpdateBounds(bool showBounds)
//    {
//        //foreach (var ownLine in ownLinesFinishedDrawing)
//        //{
//        //    ownLine.Value.ShowBounds(showBounds);
//        //}

//        //foreach (var otherLine in linesDrawnByOthers)
//        //{
//        //    otherLine.Value.ShowBounds(showBounds);
//        //}
//    }
//    #endregion

//    #region Network Draw
//    [TargetRpc]
//    private void TargetForceStopDrawing(NetworkConnection target)
//    {
//        foreach (var drawingLine in lineRenderersDrawing)
//        {
//            EndDrawUnitGesture(drawingLine.Key);
//        }

//        // NOTE: This is to force disable any possible way to be able to draw/fetch any lines   
//        StartCoroutine(ForceStopDrawingFor1Frame());
//    }

//    // TONOTE: This might cause some issues with hand menu
//    private IEnumerator ForceStopDrawingFor1Frame()
//    {
//        bool initialDrawingState = DrawingEnabled;

//        DrawingEnabled = false;
//        yield return new WaitForFixedUpdate();

//        DrawingEnabled = initialDrawingState;
//    }

//    #region Delete All Lines
//    [ServerRpc(RequireOwnership = false)]
//    private void ServerDeleteAllLines(NetworkConnection conn = null)
//    {
//        foreach (var lineBeingDrawn in linesBeingDrawn)
//        {
//            int connClientId = System.Convert.ToInt32(lineBeingDrawn.Key.Split(' ')[0]);
//            TargetForceStopDrawing(ServerManager.Clients[connClientId]);
//        }

//        RemoveAllServerLineData();

//        // TOTHINK: Might have to remove during end of frame? (Not sure how this would conflict with syncing).
//        //          No, as end of frame is when objects will be synced.

//        ObserversDeleteAllLines();
//    }

//    [Server]
//    private void RemoveAllServerLineData()
//    {
//        lineInfos.Clear();
//        linesBeingDrawn.Clear();
//        latestIndex = 0;
//    }

//    [ObserversRpc]
//    private void ObserversDeleteAllLines()
//    {
//        foreach (var ownLineDrawing in lineRenderersDrawing)
//        {
//            DeleteLine(ownLineDrawing.Value.LineReference);
//        }
//        lineRenderersDrawing.Clear();

//        foreach (var ownLineDrawn in ownLinesFinishedDrawing)
//        {
//            DeleteLine(ownLineDrawn.Value);
//        }
//        ownLinesFinishedDrawing.Clear();

//        foreach (var otherLinesDrawn in linesDrawnByOthers)
//        {
//            DeleteLine(otherLinesDrawn.Value);
//        }
//        linesDrawnByOthers.Clear();

//        indexesReadyToBeDeleted.Clear();
//    }
//    #endregion

//    #region Delete Selected Line
//    [ServerRpc(RequireOwnership = false)]
//    private void ServerDeleteLine(int serverIndex, NetworkConnection conn = null)
//    {
//        if (lineInfos.ContainsKey(serverIndex))
//        {
//            lineInfos.Remove(serverIndex);
//        }

//        var linesBeingDrawnKey = linesBeingDrawn.FirstOrDefault(x => x.Value == serverIndex).Key;

//        if (!string.IsNullOrEmpty(linesBeingDrawnKey))
//        {
//            linesBeingDrawn.Remove(linesBeingDrawnKey);
//        }

//        // TOTHINK: Might have to remove during end of frame? (Not sure how this would conflict with syncing).
//        //          No, as end of frame is when objects will be synced.

//        ObserversDeleteLine(serverIndex);
//    }

//    [ObserversRpc]
//    private void ObserversDeleteLine(int serverIndex)
//    {
//        if (ownLinesFinishedDrawing.ContainsKey(serverIndex))
//        {
//            LineReferences lineToDelete = ownLinesFinishedDrawing[serverIndex];
//            ownLinesFinishedDrawing.Remove(serverIndex);
//            DeleteLine(lineToDelete);
//            return;
//        }

//        if (linesDrawnByOthers.ContainsKey(serverIndex))
//        {
//            LineReferences lineToDelete = linesDrawnByOthers[serverIndex];
//            linesDrawnByOthers.Remove(serverIndex);
//            DeleteLine(lineToDelete);
//            return;
//        }
//    }
//    #endregion

//    #region Sync Lines for late jointers

//    [ServerRpc(RequireOwnership = false)]
//    private void ServerSyncToLatestLineValues(NetworkConnection conn = null)
//    {
//        System.Action SendServerValuesOnPostTick = null;

//        SendServerValuesOnPostTick = () => {
//            TargetSyncToLatestLineValues(conn, lineInfos, InstanceFinder.TimeManager.Tick);
//            InstanceFinder.TimeManager.OnPostTick -= SendServerValuesOnPostTick;
//            };

//        InstanceFinder.TimeManager.OnPostTick += SendServerValuesOnPostTick;
//    }

//    [TargetRpc]
//    private void TargetSyncToLatestLineValues(NetworkConnection target, Dictionary<int, LineInfo> serverLineInfos, uint serverTick)
//    {
//        #region Check for previously queued lines before server syncs to specific target
//        foreach (var initialisedLines in initialisedLinesBeforeServerUpdate)
//        {
//            if (!serverLineInfos.ContainsKey(initialisedLines.Key) && (initialisedLines.Value.ServerTicks > serverTick))
//            {
//                serverLineInfos.Add(initialisedLines.Key, new LineInfo()
//                {
//                    Position = initialisedLines.Value.Position,
//                    Rotation = initialisedLines.Value.Rotation,
//                    Points = new List<Vector3>(),
//                    FinishedDrawing = false
//                });
//            }
//        }

//        foreach (var updatedPoints in updatedLinesBeforeServerUpdate)
//        {
//            if (serverLineInfos.ContainsKey(updatedPoints.Key))
//            {
//                var sortedPointList = updatedPoints.Value.Where(t => (t.ServerTicks > serverTick)).OrderBy(p => p.ServerTicks).ToList();

//                for (int i = 0; i < sortedPointList.Count; i++)
//                {
//                    serverLineInfos[updatedPoints.Key].Points.Add(sortedPointList[i].Position);
//                }
//            }
//        }

//        foreach (var stoppedPoints in stoppedLinesBeforeServerUpdate)
//        {
//            if (serverLineInfos.ContainsKey(stoppedPoints.Key) && (stoppedPoints.Value.ServerTicks > serverTick))
//            {
//                serverLineInfos[stoppedPoints.Key].Points.Add(stoppedPoints.Value.Position);
//                serverLineInfos[stoppedPoints.Key].FinishedDrawing = true;
//            }
//        }
//        #endregion

//        foreach (var serverLineInfo in serverLineInfos)
//        {
//            LineReferences newLine = SpawnLine(serverLineInfo.Value.Position, serverLineInfo.Value.Rotation, serverLineInfo.Value.LineColour, false);

//            linesDrawnByOthers.Add(serverLineInfo.Key, newLine);

//            linesDrawnByOthers[serverLineInfo.Key].Line.positionCount += serverLineInfo.Value.Points.Count;
//            linesDrawnByOthers[serverLineInfo.Key].Line.SetPositions(serverLineInfo.Value.Points.ToArray());

//            if (serverLineInfo.Value.FinishedDrawing)
//                CalculateBoundsAndFinishLineSetup(newLine, serverLineInfo.Key);
//        }

//        syncedLatestLineValues = true;
//    }
//    #endregion

//    #region Start Draw
//    [ServerRpc(RequireOwnership = false)]
//    private void ServerStartDraw(Vector3 position, Quaternion rotation, string inputSourceName, Color lineColour, NetworkConnection conn = null)
//    {
//        string dictionaryName = $"{conn.ClientId} {inputSourceName}";

//        if (linesBeingDrawn.ContainsKey(dictionaryName))
//        {
//            Debug.LogWarning($"line key of: {dictionaryName} already exists");
//            return;
//        }

//        lineInfos.Add(latestIndex, new LineInfo()
//        {
//            Position = position,
//            Rotation = rotation,
//            Points = new List<Vector3>() { USE_LOCAL_COORDINATES ? Vector3.zero : position },
//            LineColour = lineColour,
//            FinishedDrawing = false
//        });

//        linesBeingDrawn.Add(dictionaryName, latestIndex);
//        ObserversStartDraw(position, rotation, inputSourceName, latestIndex, conn, InstanceFinder.TimeManager.Tick, lineColour);

//        latestIndex += 1;
//    }

//    [ObserversRpc]
//    private void ObserversStartDraw(Vector3 position, Quaternion rotation, string inputSourceName, int index, NetworkConnection sender, uint serverTicks, Color lineColour)
//    {
//        if (!syncedLatestLineValues)
//        {
//            if (initialisedLinesBeforeServerUpdate.ContainsKey(index))
//            {
//                Debug.LogWarning($"Drawing for line index #{index} shouldn't be initialised more than once");
//            }
//            else
//            {
//                initialisedLinesBeforeServerUpdate.Add(index, new InitialisedLinesBeforeServerUpdate()
//                {
//                    ServerTicks = serverTicks,
//                    Position = position,
//                    Rotation = rotation,
//                    InputSourceName = inputSourceName,
//                    LineColour = lineColour
//                });
//            }
//            return;
//        }

//        if (InstanceFinder.ClientManager.Connection == sender)
//        {
//            lineRenderersDrawing[inputSourceName].ServerIndex = index;
//            lineRenderersDrawing[inputSourceName].FetchedServerIndex = true;
//            return;
//        }

//        LineReferences newLine = SpawnLine(position, rotation, lineColour, false, true);
//        linesDrawnByOthers.Add(index, newLine);
//    }
//    #endregion

//    #region Update Draw
//    [ServerRpc(RequireOwnership = false)]
//    private void ServerUpdateDraw(Vector3 position, string inputSourceName, NetworkConnection conn = null)
//    {
//        string dictionaryName = $"{conn.ClientId} {inputSourceName}";

//        if (!linesBeingDrawn.ContainsKey(dictionaryName))
//        {
//            Debug.LogWarning($"line key of: {dictionaryName} doesn't exist");
//            return;
//        }

//        lineInfos[linesBeingDrawn[dictionaryName]].Points.Add(position);
//        ObserversUpdateDraw(position, linesBeingDrawn[dictionaryName], conn, InstanceFinder.TimeManager.Tick);
//    }

//    [ObserversRpc]
//    private void ObserversUpdateDraw(Vector3 position, int index, NetworkConnection sender, uint serverTicks)
//    {
//        if (!syncedLatestLineValues)
//        {
//            if (updatedLinesBeforeServerUpdate.ContainsKey(index))
//            {
//                updatedLinesBeforeServerUpdate[index].Add(new UpdatedLinePointsBeforeServerUpdate()
//                {
//                    ServerTicks = serverTicks,
//                    Position = position
//                });
//            }
//            else
//            {
//                updatedLinesBeforeServerUpdate.Add(index, new List<UpdatedLinePointsBeforeServerUpdate>());

//                updatedLinesBeforeServerUpdate[index].Add(new UpdatedLinePointsBeforeServerUpdate()
//                {
//                    ServerTicks = serverTicks,
//                    Position = position
//                });
//            }
//            return;
//        }

//        if (FishNet.InstanceFinder.ClientManager.Connection == sender)
//        {
//            return;
//        }

//        if (!linesDrawnByOthers.ContainsKey(index))
//        {
//            Debug.LogWarning($"client local serverIndex of: {index} doesn't exist");
//            return;
//        }

//        var line = linesDrawnByOthers[index].Line;

//        line.positionCount += 1;
//        line.SetPosition(line.positionCount - 1, position);
//    }
//    #endregion

//    #region End Draw
//    [ServerRpc(RequireOwnership = false)]
//    private void ServerEndDraw(Vector3 position, string inputSourceName, NetworkConnection conn = null)
//    {
//        string dictionaryName = $"{conn.ClientId} {inputSourceName}";

//        if (!linesBeingDrawn.ContainsKey(dictionaryName))
//        {
//            Debug.LogWarning($"line key of: {dictionaryName} doesn't exist");
//            return;
//        }

//        lineInfos[linesBeingDrawn[dictionaryName]].Points.Add(position);
//        lineInfos[linesBeingDrawn[dictionaryName]].FinishedDrawing = true;
//        ObserversEndDraw(position, linesBeingDrawn[dictionaryName], conn, InstanceFinder.TimeManager.Tick);
//        linesBeingDrawn.Remove(dictionaryName);
//    }

//    private HashSet<int> indexesReadyToBeDeleted = new HashSet<int>();

//    [ObserversRpc]
//    private void ObserversEndDraw(Vector3 position, int index, NetworkConnection sender, uint serverTicks)
//    {
//        if (!syncedLatestLineValues)
//        {
//            if (stoppedLinesBeforeServerUpdate.ContainsKey(index))
//            {
//                Debug.LogWarning($"Drawing for line index #{index} shouldn't be stopped more than once");
//            }
//            else
//            {
//                stoppedLinesBeforeServerUpdate.Add(index, new StoppedLinesBeforeServerUpdate()
//                {
//                    ServerTicks = serverTicks,
//                    Position = position
//                });
//            }
//            return;
//        }

//        if (InstanceFinder.ClientManager.Connection == sender)
//        {
//            if (ownLinesFinishedDrawing.ContainsKey(index))
//                CalculateBoundsAndFinishLineSetup(ownLinesFinishedDrawing[index], index);
//            else
//            {
//                //Debug.LogWarning("Own Line Renderer not finished drawing yet");
//                if (!indexesReadyToBeDeleted.Contains(index))
//                    indexesReadyToBeDeleted.Add(index);
//                else
//                    Debug.LogWarning($"Line with server index: {index} has already been queued to be deleted");
//            }
             

//            return;
//        }

//        if (!linesDrawnByOthers.ContainsKey(index))
//        {
//            Debug.LogWarning($"client local serverIndex of: {index} doesn't exist");
//            return;
//        }

//        var line = linesDrawnByOthers[index].Line;

//        line.positionCount += 1;
//        line.SetPosition(line.positionCount - 1, position);

//        CalculateBoundsAndFinishLineSetup(linesDrawnByOthers[index], index);
//    }
//    #endregion
//    #endregion
//}

//public class LineInfo
//{
//    public Vector3 Position;
//    public Quaternion Rotation;
//    public List<Vector3> Points;
//    public Color LineColour;
//    public bool FinishedDrawing;
//}

//public class LocalLineDrawInfo
//{
//    public LineReferences LineReference;
//    public Vector3 PreviousPosition;

//    public int ServerIndex;
//    public bool FetchedServerIndex;
//    public bool AbleToDraw;
//}

//public class InitialisedLinesBeforeServerUpdate
//{
//    public uint ServerTicks;
//    public Vector3 Position;
//    public Quaternion Rotation;
//    public string InputSourceName;
//    public Color LineColour;
//}

//public class UpdatedLinePointsBeforeServerUpdate
//{
//    public uint ServerTicks;
//    public Vector3 Position;
//}

//public class StoppedLinesBeforeServerUpdate
//{
//    public uint ServerTicks;
//    public Vector3 Position;
//}