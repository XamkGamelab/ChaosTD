using System.Runtime.CompilerServices;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;
using System.Collections.Generic;

namespace ChaosTD
{
    public class PlayerInputController : MonoBehaviour
    {

        [SerializeField] private TowerPlacementSystem placementSystem;
        [SerializeField] private GameStateSystem gameStateSystem;

        [SerializeField] private Material outlineMaterial;
        private MeshRenderer[] _selectedRenderers; //For outlines

        private InputAction _select1Action;
        private InputAction _select2Action;
        private InputAction _select3Action;
        private InputAction _select4Action;
        private InputAction _placeAction;


        private InputAction _pauseAction;

        private bool _placeClicked;

        private void Awake()
        {
            var actionMap = InputSystem.actions.FindActionMap("PlacementSelection");

            _select1Action = actionMap.FindAction("SelectTower1");
            _select2Action = actionMap.FindAction("SelectTower2");
            _select3Action = actionMap.FindAction("SelectTower3");
            _select4Action = actionMap.FindAction("SelectTower4");
            _placeAction = actionMap.FindAction("PlaceTower");

            _select1Action.performed += OnSelect1Performed;
            _select2Action.performed += OnSelect2Performed;
            _select3Action.performed += OnSelect3Performed;
            _select4Action.performed += OnSelect4Performed;
            _placeAction.performed += OnTowerPlacePerformed;

            var menuMap = InputSystem.actions.FindActionMap("MenuInputs");
            
            _pauseAction = menuMap.FindAction("Pause");

            _pauseAction.performed += OnPausePerformed;
            
        }
        private void Update()
        {
            if (!_placeClicked) return;
            _placeClicked = false;

            if (EventSystem.current.IsPointerOverGameObject()) return;

            if (placementSystem.selectedTower == -1)
                TrySelectTower();
            else
                placementSystem.PlaceTower();
        }

        private void OnSelect1Performed(InputAction.CallbackContext context)
        {
            if (placementSystem.selectedTower == 0)
                placementSystem.selectedTower = -1;
            else 
                placementSystem.selectedTower = 0;
        }

        private void OnSelect2Performed(InputAction.CallbackContext context)
        {
            if (placementSystem.selectedTower == 1)
                placementSystem.selectedTower = -1;
            else
                placementSystem.selectedTower = 1;
        }
        private void OnSelect3Performed(InputAction.CallbackContext context)
        {
            if (placementSystem.selectedTower == 2)
                placementSystem.selectedTower = -1;
            else
                placementSystem.selectedTower = 2;
        }
        private void OnSelect4Performed(InputAction.CallbackContext context)
        {
            if (placementSystem.selectedTower == 3)
                placementSystem.selectedTower = -1;
            else
                placementSystem.selectedTower = 3;
        }

        private void OnTowerPlacePerformed(InputAction.CallbackContext context)
        {
            _placeClicked = true;

        }
        private void TrySelectTower()
        {
            Ray ray = Camera.main.ScreenPointToRay(Mouse.current.position.ReadValue());

            TowerScriptRobot tower = null;
            if (Physics.Raycast(ray, out RaycastHit hit, 1000f, ~0, QueryTriggerInteraction.Ignore))
            {
                Debug.Log("Raycast osui: " + hit.collider.name);
                tower = hit.collider.GetComponentInParent<TowerScriptRobot>();
                tower.selectTower(true);
            }
            else
            {
                Debug.Log("Raycast ei osunut mihinkään");
            }

            if (tower != null) Debug.Log("Klikattu tornia: " + tower.name);
            SelectTower(tower);
        }

        private void SelectTower(TowerScriptRobot tower)
        {
            SetOutline(_selectedRenderers, false);

            _selectedRenderers = tower != null ? tower.GetComponentsInChildren<MeshRenderer>() : null;

            SetOutline(_selectedRenderers, true);
        }

        private void SetOutline(MeshRenderer[] renderers, bool on)
        {
            if (renderers == null) return;
            foreach (var r in renderers)
            {
                if (r == null) continue; // torni on voitu tuhota
                var mats = new List<Material>(r.sharedMaterials);
                mats.Remove(outlineMaterial);
                if (on) mats.Add(outlineMaterial);
                r.sharedMaterials = mats.ToArray();
            }
        }

        private void OnPausePerformed(InputAction.CallbackContext context)
        {
            if (gameStateSystem.gameState() == GameStateSystem.GameState.Paused)
                gameStateSystem.SwitchState(GameStateSystem.GameState.Playing);
            else
                gameStateSystem.SwitchState(GameStateSystem.GameState.Paused);
        }

        private void OnDestroy()
        {
            _select1Action.performed -= OnSelect1Performed;
            _select2Action.performed -= OnSelect2Performed;
            _select3Action.performed -= OnSelect3Performed;
            _select4Action.performed -= OnSelect4Performed;
            _placeAction.performed -= OnTowerPlacePerformed;
            _pauseAction.performed -= OnPausePerformed;
        }
    }
}