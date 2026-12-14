using UnityEngine;

public class MarzosEnable : MonoBehaviour
{
    [Header("Insert the objects into here")]
    public GameObject _object;
    
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("HandTag")) //Made By Marzo
        {
            _object.SetActive(true);
        }
    }
}