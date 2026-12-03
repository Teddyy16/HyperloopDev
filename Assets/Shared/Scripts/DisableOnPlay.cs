using UnityEngine;

namespace Shared
{
    public class DisableOnPlay : MonoBehaviour
    {
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            gameObject.SetActive(false);
        }
    }
}
