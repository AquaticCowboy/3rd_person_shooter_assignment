using UnityEngine;

public class Area_Trigger_Script : MonoBehaviour
{
    public GameObject[] zombieGroup;
    bool isTriggered;


    private void Start()
    {
        foreach(GameObject go in zombieGroup)
        {
            go.SetActive(false);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.tag == "Player" && !isTriggered)
        {
            isTriggered = true;

        }
        foreach (GameObject go in zombieGroup)
        {
            go.SetActive(true);
        }
    }
}
