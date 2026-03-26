using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Cambio_escena : MonoBehaviour
{
    public void LoadScene(string escena){
        SceneManager.LoadScene(escena);
    }
}
