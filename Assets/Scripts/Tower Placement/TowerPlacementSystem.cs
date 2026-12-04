using UnityEngine;
using UnityEngine.InputSystem;

public class TowerPlacementSystem : MonoBehaviour
{
    public TowerScriptRobot[] towers;
    public int selectedTower = -1;
    private Vector3 worldPosition;
    private TowerScriptRobot previewObject = null;
    float towerYOffset;

    public TowerScriptRobot[] ActiveTowers;


    private bool TryGetPlacementPosition(out Vector3 position)
    {
        position = default;

        int layerMask = ~LayerMask.GetMask("IgnoreMouse");
        Ray ray = Camera.main.ScreenPointToRay(Mouse.current.position.ReadValue());

        if (Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity, layerMask)
            && hit.collider.CompareTag("Placeable"))
        {
            position = hit.point;
            return true;
        }
        CheckOverlap();

        return false;
    }

    void DrawPreview(Vector3 position)
    {
        if (previewObject == null)
        {
 
            previewObject = Instantiate(towers[selectedTower], position + 
                new Vector3(0,towerYOffset,0), towers[selectedTower].transform.rotation);
            towerYOffset = GetOffset(); 
            
        }
        else
            previewObject.transform.position = position + new Vector3(0, towerYOffset, 0);
    }

    void CheckOverlap()
    {
        if (previewObject == null)
            return;

        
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
            Debug.Log(position);
            TowerScriptRobot temp;

            temp = Instantiate(towers[selectedTower], position +
               new Vector3(0, towerYOffset, 0), towers[selectedTower].transform.rotation);
            temp.activate();
            selectedTower = -1;


            Destroy(previewObject.gameObject);
        }
        else
        {
            Debug.Log("Can't place tower");
        }
    }
    // Update is called once per frame
    void Update()
    {
        if (selectedTower >= 0)
        {
            TryGetPlacementPosition(out Vector3 position);
            DrawPreview(position);
        }
    }
}
