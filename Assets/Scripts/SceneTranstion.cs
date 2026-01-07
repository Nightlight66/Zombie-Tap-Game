using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneTranstion : MonoBehaviour
{
    // Fungsi untuk pindah scene berdasarkan nama
    public void LoadScene()
    {
        SceneManager.LoadScene("ZombieGame");
    }

    public void ExitGame(){
        #if UNITY_EDITOR
            // Jika sedang di Editor, kita akan berhenti play mode
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            // Jika di build versi game, kita akan keluar dari game
            Application.Quit();
        #endif
    }
}
