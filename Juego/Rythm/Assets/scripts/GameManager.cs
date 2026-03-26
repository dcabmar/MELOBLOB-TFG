using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
#if UNITY_EDITOR
using UnityEditor;
#endif

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public AudioSource audioSource; // Asigna el AudioSource en el Inspector
    private bool isPaused = false;
    public GameObject pausa_canv;
    public GameObject game_over;
    public static bool gameOverTriggered = false;
    public float fadeDuration = 2f; // Duración del desvanecimiento (en segundos)
    private bool musicaTerminada = false;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        gameOverTriggered=false;
        try{
        game_over.SetActive(false);
        pausa_canv.SetActive(false);
        }catch{}
        try{
        Time.timeScale = 1f;       
        audioSource.UnPause();     
        }catch{}
    }

    void Update()
    {
        try{
        if (!musicaTerminada && audioSource.time >= audioSource.clip.length - 0.1f) // Le restamos un poco por seguridad
        {
            musicaTerminada = true;
            OnMusicEnd();
        }
        // Por ejemplo, pulsando la tecla Escape
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if(!gameOverTriggered){
                TogglePause();
            }
        }
        }catch{}
    }

    public void TogglePause()
    {
        isPaused = !isPaused;

        if (isPaused)
        {
            Time.timeScale = 0f;       // Detiene la física y el tiempo
            audioSource.Pause();       // Pausa la música
            pausa_canv.SetActive(true);

        }
        else
        {
            Time.timeScale = 1f;       // Restaura la física
            audioSource.UnPause();     // Reanuda la música
            pausa_canv.SetActive(false);

        }
    }

    public bool IsPaused()
    {
        return isPaused;
    }

    public static void Game_over(){
        gameOverTriggered = true;
        Instance.game_over.SetActive(true);
        Instance.StartCoroutine(Instance.FadeOutMusic());
    }

    IEnumerator FadeOutMusic()
    {
        float startPitch = audioSource.pitch;
        float startVolume = audioSource.volume;
        float timeElapsed = 0f;

        while (timeElapsed < fadeDuration)
        {

            float t = timeElapsed / fadeDuration;

            audioSource.pitch = Mathf.Lerp(startPitch, 0.5f, t);   // Baja el pitch hasta 0.5
            audioSource.volume = Mathf.Lerp(startVolume, 0f, t);   // Baja el volumen hasta 0

            timeElapsed += Time.deltaTime;
            yield return null;
        }

        // Asegura valores finales exactos
        audioSource.pitch = 0.5f;
        audioSource.volume = 0f;
        audioSource.Stop();
    }
    private void OnMusicEnd(){
        SceneManager.LoadScene("Main Menu");
    }

    public void quit(){
        #if UNITY_EDITOR
        // Si estás en el editor, detiene el modo Play
        EditorApplication.isPlaying = false;
        #else
        // Si estás en una build real, cierra el juego
        Application.Quit();
        #endif
    }

}

