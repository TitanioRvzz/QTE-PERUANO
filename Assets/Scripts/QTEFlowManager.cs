using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.Playables;

public class QTEFlowManager : MonoBehaviour
{
    [Header("Secuencia de Escenas y QTEs (Paneles del Canvas)")]
    public GameObject escena1;
    public GameObject qte1;
    public GameObject escena2;
    public GameObject qte2;
    public GameObject escena3;
    public GameObject qte3;
    public GameObject escena4;
    public GameObject qte4;
    public GameObject escenaFinal;

    [Header("UI de QTE")]
    public Image barraQTE1;
    public Image barraQTE2;
    public Image barraQTE3;
    public Image barraQTE4;
    public GameObject gameOverScreen;
    public GameObject victoriaScreen;

    [Header("Colores de la barra")]
    public Color colorInicial = Color.blue;
    public Color colorAdvertencia = Color.red;

    [Header("Config")]
    public float tiempoEntreEscenas = 2f;
    public float tiempoMaxQTE = 10f;
    public int movimientosObjetivoQTE4 = 6;

    [Header("Animaciones QTE (imágenes)")]
    public Animator qte1Animator;
    public string qte1BoolParam = "Zamarrear";

    public Animator qte2Animator;
    public string qte2TriggerLoop = "QTE 2";
    public string qte2TriggerFinal = "Levantarse";

    public Animator qte3Animator;
    public string qte3TriggerLoop = "QTE 3";
    public string qte3TriggerFinal = "Recoger";

    public Animator qte4Animator;
    public string qte4TriggerLoop = "QTE 4";
    public string qte4TriggerFinal = "Golpear";

    [Header("Timelines (opcional)")]
    public PlayableDirector escena1Timeline;
    public PlayableDirector escena2Timeline;
    public PlayableDirector escena3Timeline;
    public PlayableDirector escena4Timeline;

    private Gamepad controller;
    private int fase = 0;
    private float tiempoActual = 0f;
    private float progreso = 0f;
    private Image barraActual;

    // Para QTE4
    private int movimientosQTE4 = 0;
    private int ultimaDireccionQTE4 = 0;

    void Start()
    {
        controller = DS4.getConroller();

        ActivarSolo(escena1);

        if (gameOverScreen != null) gameOverScreen.SetActive(false);
        if (victoriaScreen != null) victoriaScreen.SetActive(false);

        fase = 0;
        tiempoActual = 0f;
        progreso = 0f;
        movimientosQTE4 = 0;

        if (escena1Timeline != null)
        {
            escena1Timeline.stopped += OnEscena1Terminada;
            escena1Timeline.Play();
        }
    }

    void Update()
    {
        if (fase < 0) return;

        if (controller == null)
        {
            try { controller = DS4.getConroller(); }
            catch { return; }
        }

        // Colores de advertencia (agregado fase 7 también)
        if ((fase == 1 || fase == 3 || fase == 5 || fase == 7) && barraActual != null)
        {
            float tiempoRestante = tiempoMaxQTE - tiempoActual;
            if (tiempoRestante < tiempoMaxQTE * 0.25f)
            {
                float alpha = Mathf.PingPong(Time.time * 2f, 1f);
                barraActual.color = new Color(colorAdvertencia.r, colorAdvertencia.g, colorAdvertencia.b, alpha);
            }
            else
            {
                barraActual.color = colorInicial;
            }
        }

        switch (fase)
        {
            case 1: // QTE1 (Zamarrear)
                EjecutarQTE(() =>
                {
                    Quaternion rot = DS4.getRotation();
                    Vector3 euler = rot.eulerAngles;
                    float movimiento = Mathf.Abs(euler.x);

                    if (qte1Animator != null)
                        qte1Animator.SetBool(qte1BoolParam, movimiento > 5f);

                    return movimiento > 5f ? 0.5f * Time.deltaTime : -0.3f * Time.deltaTime;
                },
                () =>
                {
                    if (qte1Animator != null)
                        qte1Animator.SetBool(qte1BoolParam, false);

                    ActivarSolo(escena2);
                    if (escena2Timeline != null)
                    {
                        escena2Timeline.stopped += OnEscena2Terminada;
                        escena2Timeline.Play();
                    }
                    fase = 2;
                    tiempoActual = 0f;
                });
                break;

            case 3: // QTE2 (stick arriba → mitad → stick arriba + dpad abajo)
                EjecutarQTE(() =>
                {
                    float incremento = 0f;

                    if (progreso < 0.5f)
                    {
                        if (controller.rightStick.ReadValue().y > 0.3f && !controller.dpad.down.isPressed)
                            incremento = 0.3f * Time.deltaTime;
                        else if (controller.dpad.down.isPressed)
                            incremento = -0.4f * Time.deltaTime;
                        else
                            incremento = -0.2f * Time.deltaTime;
                    }
                    else
                    {
                        if (controller.rightStick.ReadValue().y > 0.3f && controller.dpad.down.isPressed)
                            incremento = 0.3f * Time.deltaTime;
                        else
                            incremento = -0.2f * Time.deltaTime;
                    }

                    return incremento;
                },
                () =>
                {
                    if (qte2Animator != null)
                        qte2Animator.SetTrigger(qte2TriggerFinal);

                    ActivarSolo(escena3);
                    if (escena3Timeline != null)
                    {
                        escena3Timeline.stopped += OnEscena3Terminada;
                        escena3Timeline.Play();
                    }
                    fase = 4;
                });
                break;

            case 5: // QTE3 (R2 lento + L1 rápido)
                EjecutarQTE(() =>
                {
                    float incremento = 0f;
                    if (controller.rightTrigger.isPressed)
                        incremento += 0.1f * Time.deltaTime;
                    if (controller.leftShoulder.wasPressedThisFrame)
                        incremento += 0.05f;
                    if (!controller.rightTrigger.isPressed && !controller.leftShoulder.isPressed)
                        incremento -= 0.2f * Time.deltaTime;
                    return incremento;
                },
                () =>
                {
                    if (qte3Animator != null)
                        qte3Animator.SetTrigger(qte3TriggerFinal);

                    ActivarSolo(escena4);
                    if (escena4Timeline != null)
                    {
                        escena4Timeline.stopped += OnEscena4Terminada;
                        escena4Timeline.Play();
                    }
                    fase = 6;
                });
                break;

            case 7: // QTE4 (joystick izquierdo izquierda-derecha)
                tiempoActual += Time.deltaTime;

                // 🔥 forzar siempre la animación loop
                if (qte4Animator != null)
                    qte4Animator.SetTrigger(qte4TriggerLoop);

                float ejeX = controller.leftStick.ReadValue().x;
                int direccionActual = 0;
                if (ejeX > 0.3f) direccionActual = 1;
                else if (ejeX < -0.3f) direccionActual = -1;

                if (direccionActual != 0 && direccionActual != ultimaDireccionQTE4)
                {
                    movimientosQTE4++;
                    ultimaDireccionQTE4 = direccionActual;

                    if (barraActual != null)
                        barraActual.fillAmount = (float)movimientosQTE4 / movimientosObjetivoQTE4;
                }

                if (movimientosQTE4 >= movimientosObjetivoQTE4)
                {
                    if (qte4Animator != null)
                        qte4Animator.SetTrigger(qte4TriggerFinal);

                    if (barraActual != null) barraActual.gameObject.SetActive(false);
                    Victoria();
                }
                else if (tiempoActual >= tiempoMaxQTE)
                {
                    GameOver();
                }
                break;

        }
    }

    // --- Helpers ---
    void IniciarQTE(Image barra)
    {
        progreso = 0f;
        tiempoActual = 0f;
        barraActual = barra;
        if (barraActual != null)
        {
            barraActual.gameObject.SetActive(true);
            barraActual.fillAmount = 0f;
            barraActual.color = colorInicial;
        }
    }

    void EjecutarQTE(System.Func<float> actualizar, System.Action alCompletar)
    {
        tiempoActual += Time.deltaTime;
        progreso += actualizar();
        progreso = Mathf.Clamp01(progreso);

        if (barraActual != null)
            barraActual.fillAmount = progreso;

        if (progreso >= 1f)
        {
            if (barraActual != null) barraActual.gameObject.SetActive(false);
            alCompletar();
        }
        else if (tiempoActual >= tiempoMaxQTE)
        {
            GameOver();
        }
    }

    void ActivarSolo(GameObject target)
    {
        if (escena1 != null) escena1.SetActive(false);
        if (qte1 != null) qte1.SetActive(false);
        if (escena2 != null) escena2.SetActive(false);
        if (qte2 != null) qte2.SetActive(false);
        if (escena3 != null) escena3.SetActive(false);
        if (qte3 != null) qte3.SetActive(false);
        if (escena4 != null) escena4.SetActive(false);
        if (qte4 != null) qte4.SetActive(false);
        if (escenaFinal != null) escenaFinal.SetActive(false);

        if (target != null) target.SetActive(true);
    }

    void GameOver()
    {
        if (gameOverScreen != null) gameOverScreen.SetActive(true);
        fase = -1;
    }

    void Victoria()
    {
        if (victoriaScreen != null) victoriaScreen.SetActive(true);
        fase = -1;
    }

    // --- Timelines ---
    void OnEscena1Terminada(PlayableDirector director)
    {
        ActivarSolo(qte1);
        IniciarQTE(barraQTE1);
        if (qte1Animator != null) qte1Animator.SetBool(qte1BoolParam, false);
        fase = 1;
    }

    void OnEscena2Terminada(PlayableDirector director)
    {
        ActivarSolo(qte2);
        IniciarQTE(barraQTE2);
        if (qte2Animator != null) qte2Animator.SetTrigger(qte2TriggerLoop);
        fase = 3;
    }

    void OnEscena3Terminada(PlayableDirector director)
    {
        ActivarSolo(qte3);
        IniciarQTE(barraQTE3);
        if (qte3Animator != null) qte3Animator.SetTrigger(qte3TriggerLoop);
        fase = 5;
    }

    void OnEscena4Terminada(PlayableDirector director)
    {
        ActivarSolo(qte4);
        IniciarQTE(barraQTE4);
        if (qte4Animator != null) qte4Animator.SetTrigger(qte4TriggerLoop);
        fase = 7;
    }
}












