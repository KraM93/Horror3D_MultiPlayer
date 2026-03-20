using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
public class ScreamerTrigger : MonoBehaviour
{
    public GameObject screamerImage;
    public IEnumerator ActivateScreamer()
    {
        GameObject Screamer = Instantiate(screamerImage);
        yield return new WaitForSeconds(0.5f);
        Destroy(Screamer);
        Destroy(gameObject);
    }
}
