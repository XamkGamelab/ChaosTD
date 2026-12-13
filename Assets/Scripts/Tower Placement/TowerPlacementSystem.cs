using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class TowerPlacementSystem : MonoBehaviour
{
    public TowerScriptRobot[] towers;
    public TowerScriptRobot[] fusions;
    private List<TowerScriptRobot> activeTowers = new List<TowerScriptRobot>();
    private TowerScriptRobot overlapTower;
    private bool canFuse;
    float fuseRadius = 0.5f;
    public int selectedTower = -1;
    private int previewIndex = -1;
    private Vector3 worldPosition;
    private TowerScriptRobot previewObject = null;

    float towerYOffset;
    GameObject overlapObject;

    public ScoreManager scoreManager;
    public GameStateSystem gameStateSystem;
    private readonly Collider[] overlapBuffer = new Collider[32];

    private bool TryGetPlacementPosition(out Vector3 position)
    {
        position = default;
        canFuse = false;
        overlapTower = null;

        int layerMask = LayerMask.GetMask("Ground");
        Ray ray = Camera.main.ScreenPointToRay(Mouse.current.position.ReadValue());

        if (Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity, layerMask))
        {
            position = hit.point;

            // 1. Fusion first: a valid fusion skips the overlap check entirely
            overlapTower = FindNearbyTower(hit.point);
            canFuse = overlapTower != null && FindFusion() != null;
            if (canFuse)
                return true;

            // 2. Otherwise normal placement: placeable ground and nothing in the footprint
            return hit.collider.CompareTag("Placeable") && !CheckObstacles(position);
        }

        return false;
    }

    // True if anything solid is within the tower's footprint (data.size = diameter)
    bool CheckObstacles(Vector3 pos)
    {
        if (selectedTower < 0 || selectedTower >= towers.Length)
            return false;

        float radius = towers[selectedTower].data.size * 0.5f;
        int mask = ~LayerMask.GetMask("Ground");

        int count = Physics.OverlapSphereNonAlloc(
            pos, radius, overlapBuffer, mask, QueryTriggerInteraction.Ignore);

        for (int i = 0; i < count; i++)
        {
            // Ignore the preview tower itself
            if (previewObject != null && overlapBuffer[i].transform.IsChildOf(previewObject.transform))
                continue;

            return true;
        }

        return false;
    }

    void DrawPreview(Vector3 position)
    {
        if (selectedTower >= 0 && previewObject != null && previewIndex != selectedTower)
        {
            Destroy(previewObject.gameObject);
            previewObject = null;
        }
        if (previewObject == null)
        {
            previewObject = Instantiate(towers[selectedTower], position /*+ 
                new Vector3(0,towerYOffset,0)*/, towers[selectedTower].transform.rotation);
            previewIndex = selectedTower;
            towerYOffset = GetOffset();
            previewObject.selectTower(true);
            
        }
        else
            previewObject.transform.position = position /*+ new Vector3(0, towerYOffset, 0)*/;
    }


    // Finds closest active tower
    private TowerScriptRobot FindNearbyTower(Vector3 pos)
    {
        TowerScriptRobot closest = null;
        float best = fuseRadius;

        foreach (var t in activeTowers)
        {
            if (t == null) continue;

            Vector3 a = t.transform.position;
            a.y = 0;        // Ignore height

            Vector3 b = pos;
            b.y = 0;        // Ignore height

            float dist = Vector3.Distance(a, b);
            if (dist < best)
            {
                best = dist;
                closest = t;
            }
        }
        return closest;
    }


    private TowerScriptRobot FindFusion()
    {
        if (overlapTower == null || selectedTower < 0 || selectedTower >= towers.Length)
            return null;

        string name1 = overlapTower.data.towerName;
        string name2 = towers[selectedTower].data.towerName;

        foreach (var f in fusions)
        {
            string fuseName = f.data.towerName;
            if (fuseName == name1 + name2 || fuseName == name2 + name1)
                return f;
        }
        return null;
    }

    float GetOffset()
    {
        Mesh mesh = previewObject.GetComponent<MeshFilter>().mesh;
        Bounds bounds = mesh.bounds;
        return bounds.size.y / 2;
    }

    public void PlaceTower()
    {
        Debug.Log("Placed tower");
        if (selectedTower < 0 || selectedTower >= towers.Length)
        {
            Debug.Log("No tower selected");
            return;
        }


        if (TryGetPlacementPosition(out Vector3 position))
        {
            TowerScriptRobot temp;

            if (canFuse)
            {
                TowerScriptRobot fusion = FindFusion();
                if (fusion == null)
                {
                    Debug.Log("No fusion found");
                    return; 
                }
                if (scoreManager.score < fusion.data.cost)
                {
                    Debug.Log("Not enough points to fuse");
                    CancelPlacement();
                    return; 
                }
                Vector3 spawnPos = overlapTower.transform.position;
                activeTowers.Remove(overlapTower);
                Destroy(overlapTower.gameObject);

                temp = Instantiate(fusion, spawnPos, fusion.transform.rotation);
            }
            else
            {
                TowerScriptRobot prefab = towers[selectedTower];
                if (scoreManager.score < prefab.data.cost)
                {
                    Debug.Log("Not enough points to fuse");
                    CancelPlacement();
                    return;
                }
                temp = Instantiate(towers[selectedTower], 
                    position + new Vector3(0, /*towerYOffset,*/ 0),
                     towers[selectedTower].transform.rotation);
            }

            temp.activate();
            temp.selectTower(false);
            activeTowers.Add(temp);

            selectedTower = -1;
            Destroy(previewObject.gameObject);
            scoreManager.RemoveScore(temp.data.cost);
            previewObject = null;
        }
        else
        {
            Debug.Log("Can't place tower");
        }
    }
    private void CancelPlacement()
    {
        selectedTower = -1;
        if (previewObject != null)
        {
            Destroy(previewObject.gameObject);
            previewObject = null;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (gameStateSystem.gameState() == GameStateSystem.GameState.GameOver)
            return;

        if (selectedTower >= 0)
        {
            TryGetPlacementPosition(out Vector3 position);

            DrawPreview(position);
        }
        else if(previewObject != null)
        {
            Destroy(previewObject.gameObject);
            previewObject = null;
        }

    }
}
