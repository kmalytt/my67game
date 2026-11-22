using System;
using System.Collections.Generic;
using UnityEngine;

// Рух персонажа: WASD / стрілки, біг на Left Shift, рух по кліку мишки (з обходом перешкод).
// Будь-яке натискання WASD / стрілок одразу скасовує авторух.
[RequireComponent(typeof(Rigidbody2D))]
public class CharacterController2D : MonoBehaviour
{
    Rigidbody2D rigidbody2d;
    [SerializeField] float speed = 3.4f;
    [Tooltip("Множник швидкості під час бігу (Left Shift)")]
    [SerializeField] float runMultiplier = 1.4f;
    [SerializeField] KeyCode runKey = KeyCode.LeftShift;
    Vector2 motionVector;
    public Vector2 lastMotionVector;
    Animator animator;
    public bool moving;

    // Авторух по шляху
    readonly List<Vector2> path = new List<Vector2>();
    int pathIndex;
    Action onArrive;
    float stuckTimer;
    Vector2 stuckCheckPos;

    public bool IsAutoMoving => pathIndex < path.Count;
    public bool IsRunning { get; private set; }
    public Vector2 Position => rigidbody2d.position;

    void Awake()
    {
        rigidbody2d = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    private void Update()
    {
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");
        bool paused = PauseMenu.IsPaused;
        if (paused) { horizontal = 0f; vertical = 0f; }

        bool keyboard = horizontal != 0 || vertical != 0;
        if (keyboard && IsAutoMoving) CancelAutoMove();

        Vector2 animDir;
        if (!paused && IsAutoMoving)
        {
            motionVector = AutoMoveStep();
            animDir = Quantize(motionVector);
        }
        else
        {
            // Обмежуємо довжину вектора до 1, щоб по діагоналі швидкість не була вищою
            motionVector = Vector2.ClampMagnitude(new Vector2(horizontal, vertical), 1f);
            animDir = new Vector2(horizontal, vertical);
        }

        moving = motionVector.sqrMagnitude > 0.0001f;
        IsRunning = moving && !paused && Input.GetKey(runKey);

        animator.SetFloat("horizontal", animDir.x);
        animator.SetFloat("vertical", animDir.y);
        animator.SetBool("moving", moving);
        animator.speed = IsRunning ? runMultiplier : 1f;

        if (moving)
        {
            lastMotionVector = animDir.normalized;
            animator.SetFloat("lastHorizontal", animDir.x);
            animator.SetFloat("lastVertical", animDir.y);
        }
    }

    void FixedUpdate()
    {
        Move();
    }

    private void Move()
    {
        float s = speed * (IsRunning ? runMultiplier : 1f);
        rigidbody2d.linearVelocity = motionVector * s;
    }

    // 4 напрямки для анімації (за домінуючою віссю)
    static Vector2 Quantize(Vector2 v)
    {
        if (v.sqrMagnitude < 0.0001f) return Vector2.zero;
        return Mathf.Abs(v.x) >= Mathf.Abs(v.y) ? new Vector2(Mathf.Sign(v.x), 0f) : new Vector2(0f, Mathf.Sign(v.y));
    }

    // Повернутися обличчям у бік точки (для інструментів і взаємодії)
    public void FaceTowards(Vector2 direction)
    {
        var d = Quantize(direction);
        if (d == Vector2.zero) return;
        lastMotionVector = d;
        animator.SetFloat("lastHorizontal", d.x);
        animator.SetFloat("lastVertical", d.y);
    }

    // Йти в точку (шлях в обхід дерев і будівель); arrived викликається після прибуття
    public bool MoveTo(Vector2 destination, Action arrived = null)
    {
        CancelAutoMove();
        var found = GridPathfinder.FindPath(rigidbody2d.position, destination, gameObject, path);
        if (!found || path.Count == 0)
        {
            path.Clear();
            return false;
        }
        pathIndex = 0;
        onArrive = arrived;
        stuckTimer = 0f;
        stuckCheckPos = rigidbody2d.position;
        return true;
    }

    public void CancelAutoMove()
    {
        path.Clear();
        pathIndex = 0;
        onArrive = null;
    }

    Vector2 AutoMoveStep()
    {
        Vector2 pos = rigidbody2d.position;
        Vector2 d = path[pathIndex] - pos;
        bool last = pathIndex == path.Count - 1;
        float reach = last ? 0.08f : 0.25f;
        while (d.magnitude < reach)
        {
            pathIndex++;
            if (pathIndex >= path.Count)
            {
                var cb = onArrive;
                CancelAutoMove();
                cb?.Invoke();
                return Vector2.zero;
            }
            last = pathIndex == path.Count - 1;
            reach = last ? 0.08f : 0.25f;
            d = path[pathIndex] - pos;
        }

        // Застряг (наприклад, уперся в іншого персонажа) — зупиняємось
        if ((pos - stuckCheckPos).sqrMagnitude > 0.01f)
        {
            stuckCheckPos = pos;
            stuckTimer = 0f;
        }
        else
        {
            stuckTimer += Time.deltaTime;
            if (stuckTimer > 0.6f)
            {
                // Уперлися в перешкоду поруч із ціллю — все одно пробуємо діяти (колбек сам перевіряє відстань)
                var cb = onArrive;
                CancelAutoMove();
                cb?.Invoke();
                return Vector2.zero;
            }
        }

        // Плавне гальмування в останній точці
        if (last && d.magnitude < 0.3f) return d / 0.3f;
        return d.normalized;
    }
}
