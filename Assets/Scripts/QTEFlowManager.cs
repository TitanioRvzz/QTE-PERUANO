using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.Playables;

public class QTEFlowManager : MonoBehaviour
{
    public GameObject escena1;
    public GameObject qte1;
    public GameObject escena2;
    public GameObject qte2;
    public GameObject escena3;
    public GameObject qte3;
    public GameObject escenaFinal;

    public PlayableDirector escena1Timeline;
    public PlayableDirector escena2Timeline;
    public PlayableDirector escena3Timeline;

    public Image barraQTE1;
    public Image barraQTE2;
    public Image barraQTE3;
    public GameObject gameOverScreen;
    public GameObject victoriaScreen;

    public Color colorInicial = Color.blue;
    public Color colorAdvertencia = Color.red;

    public float tiempoMaxQTE = 10f;
    public float tiempoEscenaIntermedia = 2f;

    private Gamepad controller;
    private int fase = 0;
    private float tiempoActual = 0f;
    private float progreso = 0f;
    private Image barraActual;

    public Animator qte1Animator;
    public string qte1BoolParam = "Zamarrear";
    public Animator qte1ImagenAnimator;
    public string qte1ImagenBool = "Rumble";

    public Animator qte2Animator;
    public string qte2BoolParam = "QTE 2";
    public string qte2TriggerParam = "Levantarse";

    private bool levantarseEnCurso = false;

    void Start()
    {
        controller = DS4.getConroller();

        ActivarSolo(escena1);

        if (escena1Timeline != null)
        {
            escena1Timeline.stopped += OnEscena1Terminada;
            escena1Timeline.Play();
        }

        if (escena2Timeline != null)
        {
            escena2Timeline.stopped += OnEscena2Terminada;
        }

        if (escena3Timeline != null)
        {
            escena3Timeline.stopped += OnEscena3Terminada;
        }

        if (gameOverScreen != null) gameOverScreen.SetActive(false);
        if (victoriaScreen != null) victoriaScreen.SetActive(false);

        if (escena3 != null) escena3.SetActive(false);
        if (qte3 != null) qte3.SetActive(false);

        fase = 0;
        tiempoActual = 0f;
        progreso = 0f;

        Time.timeScale = 1f;
    }

    void Update()
    {
        if (fase < 0) return;

        if (controller == null)
        {
            try { controller = DS4.getConroller(); }
            catch { return; }
        }

        if ((fase == 1 || fase == 3 || fase == 5) && barraActual != null)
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
                tiempoActual += Time.deltaTime;

                Quaternion rot = DS4.getRotation();
                Vector3 euler = rot.eulerAngles;
                float movimiento = Mathf.Abs(euler.x);

                if (movimiento > 5f)
                {
                    progreso += 0.5f * Time.deltaTime;
                    if (qte1Animator != null) qte1Animator.SetBool(qte1BoolParam, true);
                    if (qte1ImagenAnimator != null) qte1ImagenAnimator.SetBool(qte1ImagenBool, true);
                }
                else
                {
                    progreso -= 0.3f * Time.deltaTime;
                    if (qte1Animator != null) qte1Animator.SetBool(qte1BoolParam, false);
                    if (qte1ImagenAnimator != null) qte1ImagenAnimator.SetBool(qte1ImagenBool, false);
                }

                progreso = Mathf.Clamp01(progreso);

                if (barraActual != null)
                    barraActual.fillAmount = progreso;

                if (progreso >= 1f)
                {
                    if (qte1Animator != null) qte1Animator.SetBool(qte1BoolParam, false);
                    if (qte1ImagenAnimator != null) qte1ImagenAnimator.SetBool(qte1ImagenBool, false);

                    ActivarSolo(escena2);
                    fase = 2;
                    tiempoActual = 0f;

                    if (escena2Timeline != null)
                    {
                        escena2Timeline.Play();
                    }
                }
                else if (tiempoActual >= tiempoMaxQTE)
                {
                    GameOver();
                }
                break;

            case 2:
                if (escena2Timeline == null)
                {
                    tiempoActual += Time.deltaTime;
                    if (tiempoActual > tiempoEscenaIntermedia)
                    {
                        ActivarSolo(qte2);
                        IniciarQTE(barraQTE2);
                        fase = 3;
                        tiempoActual = 0f;
                    }
                }
                break;

            case 3:
                tiempoActual += Time.deltaTime;

                float incremento = 0f;

                float rightY = controller.rightStick.ReadValue().y;
                Vector2 dpad = controller.dpad.ReadValue();

                if (progreso < 0.5f)
                {
                    if (rightY > 0.5f && dpad.y > -0.5f)
                        incremento = 0.3f * Time.deltaTime;
                    else
                        incremento = -0.2f * Time.deltaTime;
                }
                else
                {
                    if (rightY > 0.5f && dpad.y < -0.5f)
                        incremento = 0.3f * Time.deltaTime;
                    else
                        incremento = -0.2f * Time.deltaTime;
                }

                float progresoAnterior = progreso;
                progreso = Mathf.Clamp01(progreso + incremento);

                if (barraActual != null)
                    barraActual.fillAmount = progreso;

                if (qte2Animator != null)
                {
                    qte2Animator.SetBool(qte2BoolParam, true);

                    AnimatorStateInfo state = qte2Animator.GetCurrentAnimatorStateInfo(0);
                    if (state.IsName("Levantarse") && state.normalizedTime >= 1f)
                    {
                        levantarseEnCurso = false;
                    }

                    if (progreso > progresoAnterior)
                    {
                        if (!levantarseEnCurso)
                        {
                            qte2Animator.SetTrigger(qte2TriggerParam);
                            levantarseEnCurso = true;
                        }
                    }
                }

                if (progreso >= 1f)
                {
                    if (barraActual != null) barraActual.gameObject.SetActive(false);

                    if (qte2Animator != null)
                        qte2Animator.SetBool(qte2BoolParam, false);

                    ActivarSolo(escena3);
                    fase = 4;
                    tiempoActual = 0f;

                    if (escena3Timeline != null)
                    {
                        escena3Timeline.Play();
                    }
                }
                else if (tiempoActual >= tiempoMaxQTE)
                {
                    GameOver();
                }
                break;

            case 4:
                if (escena3Timeline == null)
                {
                    tiempoActual += Time.deltaTime;
                    if (tiempoActual > tiempoEscenaIntermedia)
                    {
                        ActivarSolo(qte3);
                        IniciarQTE(barraQTE3);
                        fase = 5;
                        tiempoActual = 0f;
                    }
                }
                break;

            case 5:
                tiempoActual += Time.deltaTime;

                float incrementoQTE3 = 0f;
                float r2Value = controller.rightTrigger.ReadValue();
                float l2Value = controller.leftTrigger.ReadValue();

                float progresoAnteriorQTE3 = progreso;

                if (progreso < 0.5f)
                {
                    if (r2Value > 0.5f && l2Value < 0.1f)
                    {
                        incrementoQTE3 = 0.4f * Time.deltaTime;
                    }
                    else
                    {
                        incrementoQTE3 = -0.2f * Time.deltaTime;
                    }
                }
                else
                {
                    if (r2Value > 0.5f && l2Value > 0.5f)
                    {
                        incrementoQTE3 = 0.4f * Time.deltaTime;

                        if (progresoAnteriorQTE3 < 0.5f)
                        {
                            incrementoQTE3 = Mathf.Max(incrementoQTE3, 0f);
                        }
                    }
                    else
                    {
                        incrementoQTE3 = -0.2f * Time.deltaTime;
                    }
                }

                progreso = Mathf.Clamp01(progreso + incrementoQTE3);

                if (barraActual != null)
                    barraActual.fillAmount = progreso;

                if (progreso >= 1f)
                {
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

    void OnEscena1Terminada(PlayableDirector director)
    {
        ActivarSolo(qte1);
        IniciarQTE(barraQTE1);
        fase = 1;
    }

    void OnEscena2Terminada(PlayableDirector director)
    {
        ActivarSolo(qte2);
        IniciarQTE(barraQTE2);
        fase = 3;
    }

    void OnEscena3Terminada(PlayableDirector director)
    {
        ActivarSolo(qte3);
        IniciarQTE(barraQTE3);
        fase = 5;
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

    void ActivarSolo(GameObject target)
    {
        if (escena1 != null) escena1.SetActive(false);
        if (qte1 != null) qte1.SetActive(false);
        if (escena2 != null) escena2.SetActive(false);
        if (qte2 != null) qte2.SetActive(false);
        if (escena3 != null) escena3.SetActive(false);
        if (qte3 != null) qte3.SetActive(false);
        if (escenaFinal != null) escenaFinal.SetActive(false);

        if (target != null) target.SetActive(true);
    }

    void GameOver()
    {
        if (gameOverScreen != null) gameOverScreen.SetActive(true);
        fase = -1;
        Time.timeScale = 0f;
    }

    void Victoria()
    {
        if (victoriaScreen != null) victoriaScreen.SetActive(true);
        fase = -1;
        Time.timeScale = 0f;
    }

    public void OnLevantarseAnimationEnd()
    {
        levantarseEnCurso = false;
    }
}








