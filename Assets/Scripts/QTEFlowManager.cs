using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.Playables;

public class QTEFlowManager : MonoBehaviour
{
    [Header("Secuencia de Escenas y QTEs")]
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

    [Header("UI QTE2")]
    public GameObject imagenMitadQTE2;  // Imagen que se activa al llegar a la mitad del QTE2

    [Header("Colores de la barra")]
    public Color colorInicial = Color.blue;
    public Color colorAdvertencia = Color.red;

    [Header("Config")]
    public float tiempoEntreEscenas = 2f;
    public float tiempoMaxQTE = 10f;
    public int movimientosObjetivoQTE4 = 6;

    [Header("Animaciones QTE")]
    public Animator qte1Animator;
    public string qte1BoolParam = "Zamarrear";
    public Animator molestadoAnimator;
    public string molestadoBoolParam = "Molestado";

    public Animator qte2Animator;
    public string qte2BoolParam = "QTE2Activo";       // Cambiado para evitar espacios
    public string qte2FinalTrigger = "Levantarse";    // Trigger

    public Animator qte3Animator;
    public string qte3BoolParam = "QTE3Activo";       // Cambiado para evitar espacios
    public string qte3FinalTrigger = "Recoger";       // Trigger

    public Animator qte4Animator;
    public string qte4BoolParam = "QTE4Activo";       // Cambiado para evitar espacios
    public string qte4FinalTrigger = "Golpear";       // Trigger

    [Header("Timelines")]
    public PlayableDirector escena1Timeline;
    public PlayableDirector escena2Timeline;
    public PlayableDirector escena3Timeline;
    public PlayableDirector escena4Timeline;

    private Gamepad controller;
    private int fase = 0;
    private float tiempoActual = 0f;
    private float progreso = 0f;
    private Image barraActual;
    private int movimientosQTE4 = 0;
    private int ultimaDireccionQTE4 = 0;

    // Variable para controlar activación única de la imagen en QTE2
    private bool imagenQTE2Activada = false;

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
        Debug.Log("Fase actual: " + fase);
        if (fase < 0) return;
        if (controller == null)
        {
            try { controller = DS4.getConroller(); }
            catch { return; }
        }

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
            case 1:
                EjecutarQTE(() =>
                {
                    Quaternion rot = DS4.getRotation();
                    Vector3 euler = rot.eulerAngles;
                    float movimiento = Mathf.Abs(euler.x);
                    bool estaZamarreando = movimiento > 5f;
                    if (qte1Animator != null) qte1Animator.SetBool(qte1BoolParam, estaZamarreando);
                    if (molestadoAnimator != null) molestadoAnimator.SetBool(molestadoBoolParam, estaZamarreando);
                    return estaZamarreando ? 0.5f * Time.deltaTime : -0.3f * Time.deltaTime;
                },
                () =>
                {
                    if (qte1Animator != null) qte1Animator.SetBool(qte1BoolParam, false);
                    if (molestadoAnimator != null) molestadoAnimator.SetBool(molestadoBoolParam, false);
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

            case 3:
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
                    {
                        Debug.Log("Activando animación final Levantarse");
                        qte2Animator.SetBool(qte2BoolParam, false);
                        qte2Animator.SetTrigger(qte2FinalTrigger);
                    }
                    ActivarSolo(escena3);
                    if (escena3Timeline != null)
                    {
                        escena3Timeline.stopped += OnEscena3Terminada;
                        escena3Timeline.Play();
                    }
                    fase = 4;
                    imagenQTE2Activada = false; // reset para siguiente vez
                    if (imagenMitadQTE2 != null)
                        imagenMitadQTE2.SetActive(false); // ocultar al completar
                });

                // Activar imagen al llegar a la mitad
                if (!imagenQTE2Activada && progreso >= 0.5f)
                {
                    imagenQTE2Activada = true;
                    if (imagenMitadQTE2 != null)
                        imagenMitadQTE2.SetActive(true);
                    Debug.Log("Imagen mitad QTE2 activada");
                }
                break;

            case 5:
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
                    {
                        Debug.Log("Activando animación final Recoger");
                        qte3Animator.SetBool(qte3BoolParam, false);
                        qte3Animator.SetTrigger(qte3FinalTrigger);
                    }
                    ActivarSolo(escena4);
                    if (escena4Timeline != null)
                    {
                        escena4Timeline.stopped += OnEscena4Terminada;
                        escena4Timeline.Play();
                    }
                    fase = 6;
                });
                break;

            case 7:
                tiempoActual += Time.deltaTime;
                if (qte4Animator != null) qte4Animator.SetBool(qte4BoolParam, true);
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
                    {
                        Debug.Log("Activando animación final Golpear");
                        qte4Animator.SetBool(qte4BoolParam, false);
                        qte4Animator.SetTrigger(qte4FinalTrigger);
                    }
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
        if (barraActual != null) barraActual.fillAmount = progreso;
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

    void OnEscena1Terminada(PlayableDirector director)
    {
        Debug.Log("Escena 1 Terminada. Transicionando a QTE1.");
        ActivarSolo(qte1);
        IniciarQTE(barraQTE1);
        fase = 1;
    }

    void OnEscena2Terminada(PlayableDirector director)
    {
        Debug.Log("Escena 2 Terminada. Transicionando a QTE2.");
        ActivarSolo(qte2);
        IniciarQTE(barraQTE2);
        if (qte2Animator != null) qte2Animator.SetBool(qte2BoolParam, true);
        if (imagenMitadQTE2 != null)
            imagenMitadQTE2.SetActive(false); // Asegura que la imagen esté oculta al iniciar QTE2
        fase = 3;
    }

    void OnEscena3Terminada(PlayableDirector director)
    {
        Debug.Log("Escena 3 Terminada. Transicionando a QTE3.");
        ActivarSolo(qte3);
        IniciarQTE(barraQTE3);
        if (qte3Animator != null) qte3Animator.SetBool(qte3BoolParam, true);
        fase = 5;
    }

    void OnEscena4Terminada(PlayableDirector director)
    {
        Debug.Log("Escena 4 Terminada. Transicionando a QTE4.");
        ActivarSolo(qte4);
        IniciarQTE(barraQTE4);
        if (qte4Animator != null) qte4Animator.SetBool(qte4BoolParam, true);
        fase = 7;
    }
}













