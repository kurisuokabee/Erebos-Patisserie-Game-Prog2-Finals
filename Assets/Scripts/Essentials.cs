using UnityEngine;

public class Essentials : MonoBehaviour
{   
    public static Essentials instance;
    void Awake()
    {
        if(instance == null)
		{
			instance = this;
		}
		else
		{
			Destroy(gameObject);
			return;
		}

		DontDestroyOnLoad(gameObject);
    }
}
