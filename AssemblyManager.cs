using UnityEngine;

public class AssemblyManager : MonoBehaviour
{
    // Drag your Socket_Cover here in the Inspector
    public GameObject coverSocketObject;

    void Start()
    {
        // STEP 1: Turn off the cover socket immediately when game starts
        coverSocketObject.SetActive(false);
    }

    public void UnlockNextStep()
    {
        // STEP 2: This runs when Impeller is snapped. Turn on the Cover socket!
        coverSocketObject.SetActive(true);
        Debug.Log("Impeller installed. Cover Step Unlocked!");
    }

    public void LockNextStep()
    {
        // STEP 3: If they remove the Impeller, turn Cover socket back off.
        coverSocketObject.SetActive(false);
    }
}