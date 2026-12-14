using UnityEngine;

public class BetterEnableDisable : MonoBehaviour
{
    [Header("Made By Marzo")]
    public bool enable;
    public bool disable;
    public GameObject[] _objects;

    void OnTriggerEnter (Collider other)
    {
        if (other.CompareTag("HandTag"))
        {
            if (enable)
            {
                foreach (GameObject obj in _objects)
                    obj.SetActive(true);
            }
            //made by marzo, dont gotta give credits
            if (disable)
            {
                foreach (GameObject obj in _objects)
                    obj.SetActive(false);
            }
        }
    }
}