using System.Collections;
using UnityEngine;

public class PlayerLocomotion : MonoBehaviour
{
    InputManager inputManager;
    AnimatorManager animatorManager;
    Transform cameraObject;
    Rigidbody playerRigidbody;

    [Header("Falling")]
    public float inAirTimer;
    public float fallingVelocity = 33;
    public float rayCastHeightOffSet = 0.5f;
    public float groundTolerance = 0.25f;   // jarak kaki ke lantai yang masih dianggap menapak
    public LayerMask groundLayer;

    [Header("Movement Flags")]
    public bool isSprinting;
    public bool isGrounded;
    public bool isJumping;
    public bool isClimbing;

    [Header("Movement Speeds")]
    public float walkingSpeed = 1.5f;
    public float runningSpeed = 5;
    public float sprintingSpeed = 8;
    public float rotationSpeed = 15;
    public float airControl = 20;           // makin besar, makin lincah belok di udara

    [Header("Jumping Speeds")]
    public float jumpHeight = 3;
    public float gravityIntensity = -15;

    [Header("Climbing")]
    public float grabHeight = 2.2f;         // tepi tertinggi yang bisa diraih, dihitung dari kaki
    public float minGrabHeight = 0.5f;
    public float grabDistance = 1f;         // jarak raih ke depan
    public float grabWindow = 0.4f;         // lama mencari pegangan setelah Space kedua

    [Header("Respawn")]
    public float respawnHeight = -8;        // jatuh lebih rendah dari ini = balik ke awal

    Vector3 startPosition;
    Quaternion startRotation;
    float lastJumpTime = -10;
    float grabUntil = -10;
    bool isFalling;
    bool isLanding;

    private void Awake()
    {
        animatorManager = GetComponent<AnimatorManager>();
        inputManager = GetComponent<InputManager>();
        playerRigidbody = GetComponent<Rigidbody>();
        cameraObject = Camera.main.transform;
        startPosition = transform.position;
        startRotation = transform.rotation;

        // Tanpa gesekan, supaya tidak menempel di dinding saat bergerak di udara
        Collider body = GetComponent<Collider>();
        body.material.dynamicFriction = 0;
        body.material.staticFriction = 0;
        body.material.frictionCombine = PhysicsMaterialCombine.Minimum;
    }

    // Dipanggil dari FixedUpdate di PlayerManager
    public void HandleAllMovements()
    {
        if (isClimbing)
            return;

        if (playerRigidbody.position.y < respawnHeight)
            Respawn();

        HandleFallingAndLanding();
        HandleMovement();
        HandleRotation();

        if (!isGrounded && Time.time < grabUntil)
            TryGrab();
    }

    // Jatuh keluar alas: kembali ke posisi awal masuk game
    private void Respawn()
    {
        playerRigidbody.linearVelocity = Vector3.zero;
        playerRigidbody.position = startPosition;
        playerRigidbody.rotation = startRotation;
        inAirTimer = 0;
        grabUntil = -10;
    }

    private Vector3 InputDirection()
    {
        Vector3 direction = cameraObject.forward * inputManager.verticalInput + cameraObject.right * inputManager.horizontalInput;
        direction.y = 0;
        return direction.normalized;
    }

    private void HandleMovement()
    {
        float speed = isSprinting ? sprintingSpeed : inputManager.moveAmount >= 0.5f ? runningSpeed : walkingSpeed;
        Vector3 target = InputDirection() * speed;
        Vector3 velocity = playerRigidbody.linearVelocity;

        if (isGrounded)
        {
            playerRigidbody.linearVelocity = target;
        }
        else
        {
            Vector3 horizontal = Vector3.MoveTowards(new Vector3(velocity.x, 0, velocity.z), target, airControl * Time.deltaTime);
            playerRigidbody.linearVelocity = new Vector3(horizontal.x, velocity.y, horizontal.z);
        }
    }

    private void HandleRotation()
    {
        Vector3 direction = InputDirection();
        if (direction == Vector3.zero)
            return;

        playerRigidbody.rotation = Quaternion.Slerp(playerRigidbody.rotation, Quaternion.LookRotation(direction), rotationSpeed * Time.deltaTime);
    }

    private void HandleFallingAndLanding()
    {
        bool wasGrounded = isGrounded;
        float groundY;
        // Sesaat setelah lompat, lantai diabaikan supaya karakter tidak ditarik turun lagi
        isGrounded = Time.time > lastJumpTime + 0.15f && FindGround(out groundY) && SnapTo(groundY);

        if (isGrounded)
        {
            if (!wasGrounded && (isJumping || isFalling))
            {
                isLanding = inputManager.moveAmount == 0;
                animatorManager.PlayTargetAnimation(isLanding ? "Landing" : "Empty", false);
            }
            else if (isLanding && inputManager.moveAmount > 0)
            {
                // Langsung jalan, animasi mendarat dibatalkan
                isLanding = false;
                animatorManager.PlayTargetAnimation("Empty", false);
            }

            inAirTimer = 0;
            isJumping = false;
            isFalling = false;
            return;
        }

        inAirTimer += Time.deltaTime;
        playerRigidbody.AddForce(Vector3.down * fallingVelocity * inAirTimer);

        if (!isJumping && !isFalling && inAirTimer > 0.15f)
        {
            isFalling = true;
            isLanding = false;
            animatorManager.PlayTargetAnimation("Falling", false);
        }
    }

    private bool FindGround(out float groundY)
    {
        groundY = 0;
        Vector3 origin = playerRigidbody.position + Vector3.up * rayCastHeightOffSet;
        RaycastHit hit;
        if (!Physics.SphereCast(origin, 0.2f, Vector3.down, out hit, rayCastHeightOffSet - 0.2f + groundTolerance, groundLayer, QueryTriggerInteraction.Ignore))
            return false;
        if (hit.normal.y < 0.35f)
            return false;

        groundY = hit.point.y;
        RaycastHit center;
        if (Physics.Raycast(origin, Vector3.down, out center, rayCastHeightOffSet + groundTolerance, groundLayer, QueryTriggerInteraction.Ignore))
            groundY = center.point.y;
        return true;
    }

    private bool SnapTo(float groundY)
    {
        Vector3 position = playerRigidbody.position;
        position.y = Mathf.Lerp(position.y, groundY, 0.4f);
        playerRigidbody.position = position;
        return true;
    }

    // Space pertama: lompat. Space kedua (di udara): raih tepi objek di depan.
    public void HandleJumping()
    {
        if (isClimbing)
            return;

        if (!isJumping && inAirTimer < 0.12f)
        {
            lastJumpTime = Time.time;
            isGrounded = false;
            isJumping = true;
            isFalling = false;
            isLanding = false;
            animatorManager.PlayTargetAnimation("Jump", false);

            Vector3 velocity = playerRigidbody.linearVelocity;
            velocity.y = Mathf.Sqrt(-2 * gravityIntensity * jumpHeight);
            playerRigidbody.linearVelocity = velocity;
        }
        else
        {
            grabUntil = Time.time + grabWindow;
        }
    }

    private void TryGrab()
    {
        Vector3 ledge;
        if (!FindLedge(out ledge))
            return;

        grabUntil = -10;
        StartCoroutine(Climb(ledge));
    }

    // Mencari permukaan atas objek di depan karakter dengan sinar dari atas ke bawah
    private bool FindLedge(out Vector3 ledge)
    {
        ledge = Vector3.zero;
        Vector3 feet = playerRigidbody.position;
        Vector3 forward = playerRigidbody.rotation * Vector3.forward;

        for (float distance = 0.3f; distance <= grabDistance; distance += 0.1f)
        {
            RaycastHit top;
            if (!RayDown(feet + forward * distance, feet.y, out top))
                continue;

            // Berdiri sedikit lebih ke dalam kalau masih ada pijakan
            RaycastHit inner;
            if (RayDown(top.point + forward * 0.2f, feet.y, out inner) && Mathf.Abs(inner.point.y - top.point.y) < 0.3f)
                top = inner;

            // Di atas kepala tidak boleh terhalang, dan harus muat untuk berdiri
            Vector3 chest = feet + Vector3.up;
            float up = Mathf.Max(0.5f, top.point.y - chest.y + 0.5f);
            if (Physics.Raycast(chest, Vector3.up, up, groundLayer, QueryTriggerInteraction.Ignore) || !CanStandAt(top.point))
                continue;

            ledge = top.point;
            return true;
        }
        return false;
    }

    private bool RayDown(Vector3 point, float feetY, out RaycastHit hit)
    {
        Vector3 origin = new Vector3(point.x, feetY + grabHeight, point.z);
        return Physics.Raycast(origin, Vector3.down, out hit, grabHeight - minGrabHeight, groundLayer, QueryTriggerInteraction.Ignore) && hit.normal.y > 0.5f;
    }

    private bool CanStandAt(Vector3 point)
    {
        Collider[] others = Physics.OverlapCapsule(point + Vector3.up * 0.5f, point + Vector3.up * 1.5f, 0.2f, groundLayer, QueryTriggerInteraction.Ignore);
        foreach (Collider other in others)
        {
            if (other.attachedRigidbody != playerRigidbody)
                return false;
        }
        return true;
    }

    private IEnumerator Climb(Vector3 ledge)
    {
        isClimbing = true;
        isJumping = false;
        isFalling = false;
        isLanding = false;
        playerRigidbody.linearVelocity = Vector3.zero;
        playerRigidbody.isKinematic = true;
        animatorManager.PlayTargetAnimation("Climb", false);

        Vector3 start = playerRigidbody.position;
        Vector3 hang = new Vector3(start.x, Mathf.Max(start.y, ledge.y - 1.9f), start.z);
        Vector3 above = new Vector3(start.x, ledge.y, start.z);

        yield return MoveBody(start, hang, 0.15f);    // pegang tepi
        yield return MoveBody(hang, above, 0.4f);     // tarik badan ke atas
        yield return MoveBody(above, ledge, 0.25f);   // naik ke permukaan

        playerRigidbody.isKinematic = false;
        playerRigidbody.linearVelocity = Vector3.zero;
        isGrounded = true;
        inAirTimer = 0;
        isClimbing = false;
        animatorManager.PlayTargetAnimation("Empty", false);
    }

    private IEnumerator MoveBody(Vector3 from, Vector3 to, float duration)
    {
        for (float time = 0; time < duration; time += Time.fixedDeltaTime)
        {
            yield return new WaitForFixedUpdate();
            playerRigidbody.MovePosition(Vector3.Lerp(from, to, Mathf.SmoothStep(0, 1, (time + Time.fixedDeltaTime) / duration)));
        }
    }
}
