using UnityEngine;

public class PlayerManager2 : MonoBehaviour
{
    [SerializeField] HUDManager hudManager;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        hudManager.UpdateSlider(35);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Die()
    {
       Invoke("GO", 4f);
    }

    void GO()
    {
        hudManager.ShowGO();
    }
}
