using UnityEngine;

public class RangeSizeIndicatorManager : MonoBehaviour
{
    [SerializeField] private GameObject rangeInd;
    [SerializeField] private GameObject sizeInd;

    private TowerScriptRobot towerScriptRobot_;

    public void Toggle(bool value)
    {
        UpdateValues();
        gameObject.SetActive(value);
    }

    void UpdateValues()
    {
        if (towerScriptRobot_ == null)
            return;

        rangeInd.transform.localScale = Vector3.one * towerScriptRobot_.data.size;
        sizeInd.transform.localScale = Vector3.one * towerScriptRobot_.data.range;
    }
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        towerScriptRobot_ = GetComponentInParent<TowerScriptRobot>();
        UpdateValues();
        Toggle(true);
    }

    // Update is called once per frame
}
