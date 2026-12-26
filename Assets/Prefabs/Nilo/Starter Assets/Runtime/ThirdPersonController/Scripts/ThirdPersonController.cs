using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

/* Note: animations are called via the controller for both the character and capsule using animator null checks
 */

namespace StarterAssets
{
    [RequireComponent(typeof(CharacterController))]
#if ENABLE_INPUT_SYSTEM
    [RequireComponent(typeof(PlayerInput))]
#endif
    public class ThirdPersonController : MonoBehaviour
    {
        [Header("Player")]
        [Tooltip("Move speed of the character in m/s")]
        public float MoveSpeed = 2.0f;

        [Tooltip("Sprint speed of the character in m/s")]
        public float SprintSpeed = 5.335f;

        [Tooltip("How fast the character turns to face movement direction")]
        [Range(0.0f, 0.3f)]
        public float RotationSmoothTime = 0.12f;

        [Tooltip("Acceleration and deceleration")]
        public float SpeedChangeRate = 10.0f;

        [Header("Audio - Pasos")]
        [Tooltip("Clips de pasos en suelo/tierra (layer Ground)")]
        public AudioClip[] FootstepAudioClips;
        [Range(0, 1)] public float FootstepAudioVolume = 0.5f;

        [Tooltip("Clips de pasos en agua (layer Water)")]
        public AudioClip[] FootstepWaterClips;
        [Range(0, 1)] public float FootstepWaterVolume = 0.6f;

        [Tooltip("Clip al aterrizar en suelo")]
        public AudioClip LandingAudioClip;
        [Range(0, 1)] public float LandingAudioVolume = 0.5f;

        [Tooltip("Clip al aterrizar en agua")]
        public AudioClip LandingWaterAudioClip;
        [Range(0, 1)] public float LandingWaterVolume = 0.7f;

        [Header("Audio - Eventos de juego")]
        [Tooltip("Sonido cuando el Mimic absorbe tu luz (tag Enemy)")]
        public AudioClip MimicDrainAudioClip;
        [Range(0, 1)] public float MimicDrainVolume = 0.8f;

        [Tooltip("Sonido cuando el hongo te cura (tag Interactable / MushroomHeal)")]
        public AudioClip MushroomHealAudioClip;
        [Range(0, 1)] public float MushroomHealVolume = 0.7f;

        [Tooltip("Sonido al saltar")]
        public AudioClip JumpAudioClip;
        [Range(0, 1)] public float JumpAudioVolume = 0.5f;

        [Header("Audio - Layers para detecci�n de superficie")]
        [Tooltip("Layer del suelo/terreno para detectar tipo de superficie en pasos")]
        public LayerMask GroundAudioLayer;
        [Tooltip("Layer del agua para detectar tipo de superficie en pasos")]
        public LayerMask WaterAudioLayer;

        [Space(10)]
        [Tooltip("The height the player can jump")]
        public float JumpHeight = 1.2f;

        [Tooltip("The character uses its own gravity value. The engine default is -9.81f")]
        public float Gravity = -15.0f;

        [Space(10)]
        [Tooltip("Time required to pass before being able to jump again. Set to 0f to instantly jump again")]
        public float JumpTimeout = 0.50f;

        [Tooltip("Time required to pass before entering the fall state. Useful for walking down stairs")]
        public float FallTimeout = 0.15f;

        [Header("Player Grounded")]
        [Tooltip("If the character is grounded or not. Not part of the CharacterController built in grounded check")]
        public bool Grounded = true;
        public int JumpCount { get; private set; }

        [Tooltip("Useful for rough ground")]
        public float GroundedOffset = -0.14f;

        [Tooltip("The radius of the grounded check. Should match the radius of the CharacterController")]
        public float GroundedRadius = 0.28f;

        [Tooltip("What layers the character uses as ground")]
        public LayerMask GroundLayers;

        [Header("Cinemachine")]
        [Tooltip("The follow target set in the Cinemachine Virtual Camera that the camera will follow")]
        public GameObject CinemachineCameraTarget;

        [Tooltip("How far in degrees can you move the camera up")]
        public float TopClamp = 70.0f;

        [Tooltip("How far in degrees can you move the camera down")]
        public float BottomClamp = -30.0f;

        [Tooltip("Additional degress to override the camera. Useful for fine tuning camera position when locked")]
        public float CameraAngleOverride = 0.0f;

        [Tooltip("For locking the camera position on all axis")]
        public bool LockCameraPosition = false;

        // cinemachine
        private float _cinemachineTargetYaw;
        private float _cinemachineTargetPitch;

        // player
        private float _speed;
        private float _animationBlend;
        private float _targetRotation = 0.0f;
        private float _rotationVelocity;
        private float _verticalVelocity;
        private float _terminalVelocity = 53.0f;

        // timeout deltatime
        private float _jumpTimeoutDelta;
        private float _fallTimeoutDelta;

        // animation IDs
        private int _animIDSpeed;
        private int _animIDGrounded;
        private int _animIDJump;
        private int _animIDFreeFall;
        private int _animIDMotionSpeed;

        // audio state
        private bool _isOnWater         = false;
        private bool _mimicDrainPlaying  = false;
        private bool _mushroomHealPlaying = false;
        private AudioSource _loopSource; // para sonidos en loop (drain, heal)

#if ENABLE_INPUT_SYSTEM
        private PlayerInput _playerInput;
#endif
        private Animator _animator;
        private CharacterController _controller;
        private StarterAssetsInputs _input;
        private GameObject _mainCamera;

        private const float _threshold = 0.01f;

        private bool _hasAnimator;

        private bool IsCurrentDeviceMouse
        {
            get
            {
#if ENABLE_INPUT_SYSTEM
                return _playerInput.currentControlScheme == "KeyboardMouse";
#else
                return false;
#endif
            }
        }

        private void Awake()
        {
            if (_mainCamera == null)
                _mainCamera = GameObject.FindGameObjectWithTag("MainCamera");

            // AudioSource dedicado para loops (drain/heal)
            _loopSource = gameObject.AddComponent<AudioSource>();
            _loopSource.spatialBlend = 0f; // 2D � sonido de UI/gameplay
            _loopSource.loop        = true;
            _loopSource.playOnAwake = false;
        }

        private void Start()
        {
            _cinemachineTargetYaw = CinemachineCameraTarget.transform.rotation.eulerAngles.y;

            _hasAnimator = TryGetComponent(out _animator);
            _controller  = GetComponent<CharacterController>();
            _input       = GetComponent<StarterAssetsInputs>();
#if ENABLE_INPUT_SYSTEM
            _playerInput = GetComponent<PlayerInput>();
#else
            Debug.LogError("Starter Assets package is missing dependencies. Please use Tools/Starter Assets/Reinstall Dependencies to fix it");
#endif
            AssignAnimationIDs();

            _jumpTimeoutDelta = JumpTimeout;
            _fallTimeoutDelta = FallTimeout;
        }

        private void Update()
        {
            _hasAnimator = TryGetComponent(out _animator);

            JumpAndGravity();
            GroundedCheck();
            Move();
            DetectSurface();
        }

        private void LateUpdate()
        {
            CameraRotation();
        }

        // -- Surface detection -------------------------------------------------
        /// <summary>
        /// Raycast hacia abajo cada frame para saber en qu� superficie est� parado.
        /// Actualiza _isOnWater para que OnFootstep use el clip correcto.
        /// </summary>
        private void DetectSurface()
        {
            if (!Grounded) return;

            RaycastHit hit;
            Vector3 origin = transform.position + Vector3.up * 0.1f;

            if (Physics.Raycast(origin, Vector3.down, out hit, 0.5f))
            {
                int hitLayer = hit.collider.gameObject.layer;
                _isOnWater = (WaterAudioLayer.value & (1 << hitLayer)) != 0;
            }
        }

        // -- Trigger / Collision audio events ----------------------------------
        private void OnTriggerEnter(Collider other)
        {
            // Hongo curativo
            if (other.CompareTag("MushroomHeal") || other.CompareTag("Interactable"))
            {
                if (MushroomHealAudioClip != null && !_mushroomHealPlaying)
                    StartLoopAudio(MushroomHealAudioClip, MushroomHealVolume);
                _mushroomHealPlaying = true;
            }
        }

        private void OnTriggerExit(Collider other)
        {
            if (other.CompareTag("MushroomHeal") || other.CompareTag("Interactable"))
            {
                _mushroomHealPlaying = false;
                if (!_mimicDrainPlaying) StopLoopAudio();
            }
        }

        private void OnControllerColliderHit(ControllerColliderHit hit)
        {
            // Agua � splash al entrar
            if (((WaterAudioLayer.value & (1 << hit.gameObject.layer)) != 0) &&
                LandingWaterAudioClip != null)
            {
                // solo si ven�a cayendo
                if (_verticalVelocity < -2f)
                    AudioSource.PlayClipAtPoint(LandingWaterAudioClip,
                        transform.position, LandingWaterVolume);
            }
        }

        // -- Public API llamado desde MimicDrain -------------------------------
        /// <summary>
        /// Llamado por MimicDrain cuando empieza a robar luz.
        /// </summary>
        public void OnMimicDrainStart()
        {
            if (MimicDrainAudioClip != null && !_mimicDrainPlaying)
                StartLoopAudio(MimicDrainAudioClip, MimicDrainVolume);
            _mimicDrainPlaying = true;
        }

        /// <summary>
        /// Llamado por MimicDrain cuando deja de robar luz.
        /// </summary>
        public void OnMimicDrainStop()
        {
            _mimicDrainPlaying = false;
            if (!_mushroomHealPlaying) StopLoopAudio();
        }

        // -- Loop audio helpers ------------------------------------------------
        private void StartLoopAudio(AudioClip clip, float volume)
        {
            if (_loopSource == null || clip == null) return;
            if (_loopSource.clip == clip && _loopSource.isPlaying) return;
            _loopSource.clip   = clip;
            _loopSource.volume = volume;
            _loopSource.Play();
        }

        private void StopLoopAudio()
        {
            if (_loopSource == null) return;
            _loopSource.Stop();
            _loopSource.clip = null;
        }

        // -- Existing methods (unchanged) --------------------------------------
        private void AssignAnimationIDs()
        {
            _animIDSpeed       = Animator.StringToHash("Speed");
            _animIDGrounded    = Animator.StringToHash("Grounded");
            _animIDJump        = Animator.StringToHash("Jump");
            _animIDFreeFall    = Animator.StringToHash("FreeFall");
            _animIDMotionSpeed = Animator.StringToHash("MotionSpeed");
        }

        private void GroundedCheck()
        {
            Vector3 spherePosition = new Vector3(transform.position.x,
                transform.position.y - GroundedOffset, transform.position.z);
            Grounded = Physics.CheckSphere(spherePosition, GroundedRadius, GroundLayers,
                QueryTriggerInteraction.Ignore);

            if (_hasAnimator)
                _animator.SetBool(_animIDGrounded, Grounded);
        }

        private void CameraRotation()
        {
            if (_input.look.sqrMagnitude >= _threshold && !LockCameraPosition)
            {
                float deltaTimeMultiplier = IsCurrentDeviceMouse ? 1.0f : Time.deltaTime;
                _cinemachineTargetYaw   += _input.look.x * deltaTimeMultiplier;
                _cinemachineTargetPitch += _input.look.y * deltaTimeMultiplier;
            }

            _cinemachineTargetYaw   = ClampAngle(_cinemachineTargetYaw,   float.MinValue, float.MaxValue);
            _cinemachineTargetPitch = ClampAngle(_cinemachineTargetPitch,  BottomClamp,    TopClamp);

            CinemachineCameraTarget.transform.rotation = Quaternion.Euler(
                _cinemachineTargetPitch + CameraAngleOverride,
                _cinemachineTargetYaw, 0.0f);
        }

        private void Move()
        {
            float targetSpeed = _input.sprint ? SprintSpeed : MoveSpeed;
            if (_input.move == Vector2.zero) targetSpeed = 0.0f;

            float currentHorizontalSpeed = new Vector3(
                _controller.velocity.x, 0.0f, _controller.velocity.z).magnitude;

            float speedOffset     = 0.1f;
            float inputMagnitude  = _input.analogMovement ? _input.move.magnitude : 1f;

            if (currentHorizontalSpeed < targetSpeed - speedOffset ||
                currentHorizontalSpeed > targetSpeed + speedOffset)
            {
                _speed = Mathf.Lerp(currentHorizontalSpeed, targetSpeed * inputMagnitude,
                    Time.deltaTime * SpeedChangeRate);
                _speed = Mathf.Round(_speed * 1000f) / 1000f;
            }
            else
            {
                _speed = targetSpeed;
            }

            _animationBlend = Mathf.Lerp(_animationBlend, targetSpeed, Time.deltaTime * SpeedChangeRate);
            if (_animationBlend < 0.01f) _animationBlend = 0f;

            Vector3 inputDirection = new Vector3(_input.move.x, 0.0f, _input.move.y).normalized;

            if (_input.move != Vector2.zero)
            {
                _targetRotation = Mathf.Atan2(inputDirection.x, inputDirection.z) * Mathf.Rad2Deg +
                                  _mainCamera.transform.eulerAngles.y;
                float rotation = Mathf.SmoothDampAngle(transform.eulerAngles.y, _targetRotation,
                    ref _rotationVelocity, RotationSmoothTime);
                transform.rotation = Quaternion.Euler(0.0f, rotation, 0.0f);
            }

            Vector3 targetDirection = Quaternion.Euler(0.0f, _targetRotation, 0.0f) * Vector3.forward;

            _controller.Move(targetDirection.normalized * (_speed * Time.deltaTime) +
                             new Vector3(0.0f, _verticalVelocity, 0.0f) * Time.deltaTime);

            if (_hasAnimator)
            {
                _animator.SetFloat(_animIDSpeed,       _animationBlend);
                _animator.SetFloat(_animIDMotionSpeed, inputMagnitude);
            }
        }

        private void JumpAndGravity()
        {
            if (Grounded)
            {
                _fallTimeoutDelta = FallTimeout;

                if (_hasAnimator)
                {
                    _animator.SetBool(_animIDJump,     false);
                    _animator.SetBool(_animIDFreeFall, false);
                }

                if (_verticalVelocity < 0.0f)
                    _verticalVelocity = -2f;

                if (_input.jump && _jumpTimeoutDelta <= 0.0f)
                {
                    _verticalVelocity = Mathf.Sqrt(JumpHeight * -2f * Gravity);
                    JumpCount++;

                    // Sonido de salto
                    if (JumpAudioClip != null)
                        AudioSource.PlayClipAtPoint(JumpAudioClip,
                            transform.TransformPoint(_controller.center), JumpAudioVolume);

                    if (_hasAnimator)
                        _animator.SetBool(_animIDJump, true);
                }

                if (_jumpTimeoutDelta >= 0.0f)
                    _jumpTimeoutDelta -= Time.deltaTime;
            }
            else
            {
                _jumpTimeoutDelta = JumpTimeout;

                if (_fallTimeoutDelta >= 0.0f)
                    _fallTimeoutDelta -= Time.deltaTime;
                else if (_hasAnimator)
                    _animator.SetBool(_animIDFreeFall, true);

                _input.jump = false;
            }

            if (_verticalVelocity < _terminalVelocity)
                _verticalVelocity += Gravity * Time.deltaTime;
        }

        private static float ClampAngle(float lfAngle, float lfMin, float lfMax)
        {
            if (lfAngle < -360f) lfAngle += 360f;
            if (lfAngle > 360f)  lfAngle -= 360f;
            return Mathf.Clamp(lfAngle, lfMin, lfMax);
        }

        private void OnDrawGizmosSelected()
        {
            Color transparentGreen = new Color(0.0f, 1.0f, 0.0f, 0.35f);
            Color transparentRed   = new Color(1.0f, 0.0f, 0.0f, 0.35f);

            Gizmos.color = Grounded ? transparentGreen : transparentRed;
            Gizmos.DrawSphere(
                new Vector3(transform.position.x,
                            transform.position.y - GroundedOffset,
                            transform.position.z),
                GroundedRadius);
        }

        // -- Animation Events (llamados desde las animaciones) -----------------

        private void OnFootstep(AnimationEvent animationEvent)
        {
            if (animationEvent.animatorClipInfo.weight <= 0.5f) return;

            if (_isOnWater)
            {
                // Pasos en agua
                if (FootstepWaterClips != null && FootstepWaterClips.Length > 0)
                {
                    int index = Random.Range(0, FootstepWaterClips.Length);
                    AudioSource.PlayClipAtPoint(FootstepWaterClips[index],
                        transform.TransformPoint(_controller.center), FootstepWaterVolume);
                }
            }
            else
            {
                // Pasos en suelo
                if (FootstepAudioClips != null && FootstepAudioClips.Length > 0)
                {
                    int index = Random.Range(0, FootstepAudioClips.Length);
                    AudioSource.PlayClipAtPoint(FootstepAudioClips[index],
                        transform.TransformPoint(_controller.center), FootstepAudioVolume);
                }
            }
        }

        private void OnLand(AnimationEvent animationEvent)
        {
            if (animationEvent.animatorClipInfo.weight <= 0.5f) return;

            if (_isOnWater)
            {
                if (LandingWaterAudioClip != null)
                    AudioSource.PlayClipAtPoint(LandingWaterAudioClip,
                        transform.TransformPoint(_controller.center), LandingWaterVolume);
            }
            else
            {
                if (LandingAudioClip != null)
                    AudioSource.PlayClipAtPoint(LandingAudioClip,
                        transform.TransformPoint(_controller.center), LandingAudioVolume);
            }
        }
    }
}