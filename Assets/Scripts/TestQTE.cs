using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class TestQTE : MonoBehaviour
{
    [Header("Escenas e imágenes")]
    public Image escenaInicial;
    public Image escenaIntermedia;
    public Image escenaFinal;
    public Image qte1Imagen;
    public Image qte2Imagen;
    public Image qte3Imagen;

    [Header("UI de juego")]
    public Image barraQTE;
    public GameObject gameOverScreen;
    public GameObject victoriaScreen;

    [Header("Canvas")]
    public GameObject qteCanvas;

    [Header("Tiempos")]
    public float tiempoEntreFases = 2f;
    public float tiempoMax = 10f;

    [Header("Colores de la barra")]
    public Color colorInicial = Color.blue;
    public Color colorAdvertencia = Color.red;

    private Gamepad controller;
    private int fase = 0;
    private float progreso = 0f;
    private float tiempoActual = 0f;
    private int ultimaDireccion = 0;

    void OnEnable()
    {
        Time.timeScale = 1f;
    }

    void Awake()
    {
        Time.timeScale = 1f; // por si se carga directo esta escena

        if (qteCanvas != null) qteCanvas.SetActive(true);

        if (qteCanvas != null)
        {
            foreach (Transform child in qteCanvas.transform)
                child.gameObject.SetActive(false);
        }

        if (escenaInicial != null) escenaInicial.gameObject.SetActive(true);

        if (barraQTE != null)
        {
            barraQTE.gameObject.SetActive(false);
            barraQTE.fillAmount = 0f;
            barraQTE.color = colorInicial;
        }

        if (gameOverScreen != null) gameOverScreen.SetActive(false);
        if (victoriaScreen != null) victoriaScreen.SetActive(false);

        fase = 0;
        tiempoActual = 0f;
        progreso = 0f;
        ultimaDireccion = 0;
    }

    void Start()
    {
        controller = DS4.getConroller();
    }

    void Update()
    {
        if (fase < 0 || fase > 6) return;

        if (controller == null)
        {
            try { controller = DS4.getConroller(); }
            catch { }
            return;
        }

        if ((fase == 1 || fase == 3 || fase == 5) && barraQTE != null)
        {
            float tiempoRestante = tiempoMax - tiempoActual;

            if (tiempoRestante < tiempoMax * 0.25f)
            {
                float alpha = Mathf.PingPong(Time.time * 2f, 1f);
                barraQTE.color = new Color(colorAdvertencia.r, colorAdvertencia.g, colorAdvertencia.b, alpha);
            }
            else
            {
                barraQTE.color = colorInicial;
            }
        }

        switch (fase)
        {
            case 0: // Imagen inicial
                tiempoActual += Time.deltaTime;
                if (tiempoActual > tiempoEntreFases)
                {
                    escenaInicial.gameObject.SetActive(false);
                    qte1Imagen.gameObject.SetActive(true);

                    barraQTE.gameObject.SetActive(true);
                    progreso = 0f;
                    barraQTE.fillAmount = 0f;
                    barraQTE.color = colorInicial;

                    fase = 1;
                    tiempoActual = 0f;
                }
                break;

            case 1: // QTE1 (giroscopio)
                tiempoActual += Time.deltaTime;

                Quaternion rot = DS4.getRotation();
                float movimiento = Mathf.Abs(rot.eulerAngles.x);

                if (movimiento > 0.2f)
                    progreso += Time.deltaTime * 0.5f;
                else
                    progreso -= Time.deltaTime * 0.3f;

                progreso = Mathf.Clamp01(progreso);
                barraQTE.fillAmount = progreso;

                if (progreso >= 1f)
                {
                    qte1Imagen.gameObject.SetActive(false);
                    barraQTE.gameObject.SetActive(false);

                    escenaIntermedia.gameObject.SetActive(true);
                    fase = 2;
                    progreso = 0f;
                    tiempoActual = 0f;
                }
                else if (tiempoActual >= tiempoMax) GameOver();
                break;

            case 2: // Imagen intermedia 1
                tiempoActual += Time.deltaTime;
                if (tiempoActual > tiempoEntreFases)
                {
                    escenaIntermedia.gameObject.SetActive(false);
                    qte2Imagen.gameObject.SetActive(true);

                    barraQTE.gameObject.SetActive(true);
                    progreso = 0f;
                    barraQTE.fillAmount = 0f;
                    barraQTE.color = colorInicial;

                    fase = 3;
                    tiempoActual = 0f;
                }
                break;

            case 3: // QTE2 (triángulo)
                tiempoActual += Time.deltaTime;

                if (controller.buttonNorth.wasPressedThisFrame)
                    progreso += 0.1f;
                else
                    progreso -= Time.deltaTime * 0.2f;

                progreso = Mathf.Clamp01(progreso);
                barraQTE.fillAmount = progreso;

                if (progreso >= 1f)
                {
                    qte2Imagen.gameObject.SetActive(false);
                    barraQTE.gameObject.SetActive(false);

                    escenaFinal.gameObject.SetActive(true);
                    fase = 4;
                    progreso = 0f;
                    tiempoActual = 0f;
                }
                else if (tiempoActual >= tiempoMax) GameOver();
                break;

            case 4: // Imagen intermedia 2
                tiempoActual += Time.deltaTime;
                if (tiempoActual > tiempoEntreFases)
                {
                    escenaFinal.gameObject.SetActive(false);
                    qte3Imagen.gameObject.SetActive(true);

                    barraQTE.gameObject.SetActive(true);
                    progreso = 0f;
                    barraQTE.fillAmount = 0f;
                    barraQTE.color = colorInicial;

                    fase = 5;
                    tiempoActual = 0f;
                }
                break;

            case 5: // QTE3 (joystick derecho alternando arriba/abajo)
                tiempoActual += Time.deltaTime;

                float ejeY = controller.rightStick.ReadValue().y;
                int direccionActual = 0;

                if (ejeY > 0.3f) direccionActual = 1;
                else if (ejeY < -0.3f) direccionActual = -1;

                if (direccionActual != 0 && direccionActual != ultimaDireccion)
                {
                    progreso += 0.1f;
                    ultimaDireccion = direccionActual;
                }

                if (direccionActual == 0)
                    progreso -= Time.deltaTime * 0.1f;

                progreso = Mathf.Clamp01(progreso);
                barraQTE.fillAmount = progreso;

                if (progreso >= 1f)
                {
                    qte3Imagen.gameObject.SetActive(false);
                    barraQTE.gameObject.SetActive(false);
                    Victoria();
                }
                else if (tiempoActual >= tiempoMax) GameOver();
                break;
        }
    }

    void GameOver()
    {
        Debug.Log("[GAME OVER]");
        if (qteCanvas != null) qteCanvas.SetActive(false);
        if (gameOverScreen != null) gameOverScreen.SetActive(true);
        fase = -1;
        Time.timeScale = 1f;
    }

    void Victoria()
    {
        Debug.Log("[VICTORIA]");
        if (qteCanvas != null) qteCanvas.SetActive(false);
        if (victoriaScreen != null) victoriaScreen.SetActive(true);
        fase = 6;
        Time.timeScale = 1f;
    }
}








