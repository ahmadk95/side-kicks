/*using UnityEngine;

public class GameEntryPoint : MonoBehaviour
{
    [SerializeField] private PetStatusService status;
    [SerializeField] public PetActionService actions;

    [Tooltip("Prefab to spawn")]
    public GameObject characterPrefab;

    [Tooltip("World position to spawn at")]
    public Vector3 spawnPosition = new Vector3(1137.5f,0.772f,-639.629f);

    [Tooltip("Euler rotation (degrees) to spawn with")]
    public Vector3 spawnEulerRotation = Vector3.zero;

    void Start()
    {
        Debug.Log("[GameBootstrap] Virtual Pet started");


        if (characterPrefab == null)
        {
            Debug.LogError("[SimpleSpawner] characterPrefab is not assigned!");
            return;
        }

        Quaternion rot = Quaternion.Euler(spawnEulerRotation);
        actions.anim= Instantiate(characterPrefab, spawnPosition, rot).GetComponent<FoxyAnimator>();

        Debug.Log($"[SimpleSpawner] Spawned {characterPrefab.name} at {spawnPosition} with rotation {spawnEulerRotation}");
    }
}
*/
using UnityEngine;



public class GameEntryPoint : MonoBehaviour
{
    [Header("Services")]
    [SerializeField] private PetStatusService status;
    [SerializeField] public PetActionService actions;

    [Header("Prefab")]
    [Tooltip("Prefab to spawn (should contain the FoxyAnimator component)")]
    public GameObject characterPrefab;
    
    [Header("Camera")]
    public Camera mainCam ;

    [Header("Spawn points (set 3 Transforms)")]
    [Tooltip("Set exactly 3 Transforms in inspector - position & rotation will be used for spawning the character")]
    [SerializeField] private Transform[] spawnPoints = new Transform[3];

    [Header("Camera points (set 3 Transforms)")]
    [Tooltip("Set exactly 3 Transforms in inspector - position & rotation will be applied to the Main Camera")]
    [SerializeField] private Transform[] cameraPoints = new Transform[3];

    [Header("Behaviour")]
    [Tooltip("If true, will automatically call StartGame() on Awake. If you want to use a UI button, leave false.")]
    [SerializeField] private bool autoStartOnAwake = false;

    // PlayerPrefs key used for selected room (0,1,2)
    private const string PREF_KEY = "SelectedRoomIndex";

    public GameObject spawnedCharacter;

    private void Awake()
    {
        // basic validation
        if (characterPrefab == null)
            Debug.LogError("[GameBootstrap] characterPrefab is not assigned!");

        if (spawnPoints == null || spawnPoints.Length != 3)
            Debug.LogWarning("[GameBootstrap] Expected 3 spawnPoints. Please assign exactly 3 Transforms in inspector.");

        if (cameraPoints == null || cameraPoints.Length != 3)
            Debug.LogWarning("[GameBootstrap] Expected 3 cameraPoints. Please assign exactly 3 Transforms in inspector.");
    }

    private void Start()
    {
        Debug.Log("[GameBootstrap] Ready");
        if (autoStartOnAwake)
            PlayGame();
    }

    /// <summary>
    /// Call this from your Game Start button. Reads SelectedRoom (int) from PlayerPrefs (default 0),
    /// spawns the character at the corresponding spawn point and sets the main camera to the corresponding camera point.
    /// </summary>
    public void StartGame()
    {
        if (characterPrefab == null)
        {
            Debug.LogError("[GameBootstrap] characterPrefab is not assigned! Aborting StartGame.");
            return;
        }

        if (spawnedCharacter)
        {
            Destroy(spawnedCharacter);
        }
        
        int selectedRoom = PlayerPrefs.GetInt(PREF_KEY, 1);
        selectedRoom = Mathf.Clamp(selectedRoom, 0, 2);

        // Validate arrays
        if (spawnPoints == null || spawnPoints.Length <= selectedRoom || spawnPoints[selectedRoom] == null)
        {
            Debug.LogError($"[GameBootstrap] spawnPoints[{selectedRoom}] not assigned. Cannot spawn character.");
            return;
        }

        if (cameraPoints == null || cameraPoints.Length <= selectedRoom || cameraPoints[selectedRoom] == null)
        {
            Debug.LogError($"[GameBootstrap] cameraPoints[{selectedRoom}] not assigned. Cannot set camera.");
            return;
        }

        // Spawn character
        Transform spawn = spawnPoints[selectedRoom];
        spawnedCharacter = Instantiate(characterPrefab, spawn.position, spawn.rotation);
        Debug.Log($"[GameBootstrap] Spawned {characterPrefab.name} in room {selectedRoom} at {spawn.position}");

        // Try to assign FoxyAnimator to actions.anim (if component exists)
        var foxyAnim = spawnedCharacter.GetComponent<FoxyAnimator>();
        if (foxyAnim != null)
        {
            // attempt assignment - make sure types match in your project (FoxyAnimator vs FoxyAnimatorScript)
            actions.anim = foxyAnim;
            Debug.Log("[GameBootstrap] Assigned FoxyAnimator to PetActionService.anim");
        }
        else
        {
            Debug.LogWarning("[GameBootstrap] Spawned prefab has no FoxyAnimator component. PetActionService.anim not assigned.");
        }

        // Set camera transform to selected camera point
       
        if (mainCam != null)
        {
            Transform camPoint = cameraPoints[selectedRoom];
            
            // exact world match
            mainCam.transform.SetPositionAndRotation(camPoint.position, camPoint.rotation);
           // mainCam.transform.position = camPoint.position;
            //mainCam.transform.eulerAngles = new Vector3(camPoint.rotation.x,camPoint.rotation.y,camPoint.rotation.z);
            Debug.Log($"[GameBootstrap] Set Main Camera to room {selectedRoom} transform");
        }
        else
        {
            Debug.LogWarning("[GameBootstrap] No Main Camera found in scene (Camera.main is null).");
        }
    }

    public void PlayGame()
    {
        if (characterPrefab == null)
        {
            Debug.LogError("[GameBootstrap] characterPrefab is not assigned! Aborting StartGame.");
            return;
        }

        if (spawnedCharacter)
        {
            Destroy(spawnedCharacter);
        }
        
        // int selectedRoom = PlayerPrefs.GetInt(PREF_KEY, 1);
        // selectedRoom = Mathf.Clamp(selectedRoom, 0, 2);

        // Validate arrays
        // if (spawnPoints == null || spawnPoints.Length <= selectedRoom || spawnPoints[selectedRoom] == null)
        // {
        //     Debug.LogError($"[GameBootstrap] spawnPoints[{selectedRoom}] not assigned. Cannot spawn character.");
        //     return;
        // }

        // if (cameraPoints == null || cameraPoints.Length <= selectedRoom || cameraPoints[selectedRoom] == null)
        // {
        //     Debug.LogError($"[GameBootstrap] cameraPoints[{selectedRoom}] not assigned. Cannot set camera.");
        //     return;
        // }

        // Spawn character
        Transform spawn = spawnPoints[0];
        spawnedCharacter = Instantiate(characterPrefab, spawn.position, spawn.rotation);
        Debug.Log($"[GameBootstrap] Spawned {characterPrefab.name} in room {0} at {spawn.position}");

        // Try to assign FoxyAnimator to actions.anim (if component exists)
        var foxyAnim = spawnedCharacter.GetComponent<FoxyAnimator>();
        if (foxyAnim != null)
        {
            // attempt assignment - make sure types match in your project (FoxyAnimator vs FoxyAnimatorScript)
            actions.anim = foxyAnim;
            Debug.Log("[GameBootstrap] Assigned FoxyAnimator to PetActionService.anim");
        }
        else
        {
            Debug.LogWarning("[GameBootstrap] Spawned prefab has no FoxyAnimator component. PetActionService.anim not assigned.");
        }

        // Set camera transform to selected camera point
       
        if (mainCam != null)
        {
            Transform camPoint = cameraPoints[0];
            
            // exact world match
            mainCam.transform.SetPositionAndRotation(camPoint.position, camPoint.rotation);
           // mainCam.transform.position = camPoint.position;
            //mainCam.transform.eulerAngles = new Vector3(camPoint.rotation.x,camPoint.rotation.y,camPoint.rotation.z);
            Debug.Log($"[GameBootstrap] Set Main Camera to room {0} transform");
        }
        else
        {
            Debug.LogWarning("[GameBootstrap] No Main Camera found in scene (Camera.main is null).");
        }
    }

    public void HideFoxy()
    {
        if (spawnedCharacter)
        {
            spawnedCharacter.SetActive(false);
        }
    }

    public void ShowFoxy()
    {
        if (spawnedCharacter)
        {
            spawnedCharacter.SetActive(true);
        }
    }

}


