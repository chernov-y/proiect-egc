using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using TMPro; // Necesar pentru TextMeshPro

namespace Player
{
    public class Player : MonoBehaviour
    {
        private static readonly int RealState = Animator.StringToHash("state");
        private Rigidbody2D _rigidbody;
        private SpriteRenderer _spriteRenderer;
        private Animator _animator;
        private AudioSource _audioSource;
        private bool _isJumpKeyPressed;
        [Header("Sistem Restanta")]
        public GameObject restantaPrefab;
        private float _idleTimer;
        private Vector3 _lastPos;
        [SerializeField] private float idleLimit = 15f;

        public bool EnableControl { get; set; }

        [Header("Movement")]
        [SerializeField] private float moveSpeed = 5.0f;
        private float _horizontalMovement;

        [Header("Jumping")]
        [SerializeField] private float jumpForce = 10.0f;

        [Header("Lives")]
        [SerializeField] private int lives = 5;

        [Header("Economy")]
        [SerializeField] private int collectedCoins = 0;
        [SerializeField] private TextMeshProUGUI coinText; // Trage aici textul din Canvas

        [Header("GroundCheck")]
        [SerializeField] private Transform groundCheckPos;
        [SerializeField] private Vector2 groundCheckSize = new Vector2(0.5f, 0.05f);
        [SerializeField] private LayerMask groundLayer;

        [Header("Gravity Settings")]
        [SerializeField] private float fallMultiplier = 2.5f;
        [SerializeField] private float lowJumpMultiplier = 2f;

        [Header("Audio Effects")]
        [SerializeField] private AudioClip jumpSound;
        [SerializeField] private AudioClip spawnSound;

        [Header("Hearts")]
        [SerializeField] private Image[] hearts;
        [SerializeField] private Sprite aliveHeart;
        [SerializeField] private Sprite deadHeart;
        public int keysCollected = 0;
        public TMPro.TextMeshProUGUI keyUIText;

        [Header("Respawn Settings")]
        [SerializeField] private Vector3 spawnPosition;

        private States State
        {
            // get => (States)_animator.GetInteger(RealState);
            set => _animator.SetInteger(RealState, (int)value);
        }

        void Awake()
        {
            _rigidbody = GetComponent<Rigidbody2D>();
            _spriteRenderer = GetComponentInChildren<SpriteRenderer>();
            _animator = GetComponent<Animator>();
            _audioSource = GetComponent<AudioSource>();
            EnableControl = true;

            // Actualizăm textul la pornire ca să arate 0 (sau valoarea salvată)
            UpdateCoinUI();
        }

        public void AddKey()
        {
            keysCollected++;
            if (keyUIText != null)
            {
                keyUIText.text = "Keys: " + keysCollected;
                // Opțional: poți adăuga o animație de mărire temporară a textului aici
            }
        }
        void Update()
        {
            if (!EnableControl) return;

            // movement
            _rigidbody.linearVelocity = new Vector2(_horizontalMovement * moveSpeed, _rigidbody.linearVelocity.y);

            // long jump
            if (_rigidbody.linearVelocity.y < 0)
            {
                _rigidbody.linearVelocity += Vector2.up * (Physics2D.gravity.y * (fallMultiplier - 1) * Time.deltaTime);
            }
            // short jump
            else if (_rigidbody.linearVelocity.y > 0 && !_isJumpKeyPressed)
            {
                _rigidbody.linearVelocity += Vector2.up * (Physics2D.gravity.y * (lowJumpMultiplier - 1) * Time.deltaTime);
            }

            UpdateAnimationState();
            HandleRestantaTimer();
        }


        void HandleRestantaTimer()
        {
            // Dacă te miști, resetăm timer-ul
            if (Vector3.Distance(transform.position, _lastPos) > 0.01f)
            {
                _idleTimer = 0;
                _lastPos = transform.position;
            }
            else
            {
                _idleTimer += Time.deltaTime;
            }

            // Dacă au trecut 10 secunde
            if (_idleTimer >= 10f)
            {
                _idleTimer = 0;
                SpawnRestanta();
            }
        }

        void SpawnRestanta()
        {
            Vector3 spawnPos = transform.position + new Vector3(Random.Range(-4, 4), 4, 0);
            Instantiate(restantaPrefab, spawnPos, Quaternion.identity);
        }
        public void Move(InputAction.CallbackContext context)
        {
            if (!EnableControl) return;

            if (IsGrounded())
                State = States.Run;

            _horizontalMovement = context.ReadValue<Vector2>().x;

            _spriteRenderer.flipX = _horizontalMovement switch
            {
                > 0.0f => false,
                < 0.0f => true,
                _ => _spriteRenderer.flipX
            };
        }

        public void Jump(InputAction.CallbackContext context)
        {
            if (!EnableControl) return;

            if (context.performed && IsGrounded())
            {
                PlayJumpSound();
                _rigidbody.linearVelocity = new Vector2(_rigidbody.linearVelocity.x, jumpForce);
                _isJumpKeyPressed = true;
            }

            if (context.canceled && _rigidbody.linearVelocity.y > 0)
            {
                _rigidbody.linearVelocity = new Vector2(_rigidbody.linearVelocity.x, _rigidbody.linearVelocity.y * 0.5f);
                _isJumpKeyPressed = false;
            }

            if (!IsGrounded())
                State = States.Jump;
        }

        public bool IsGrounded()
        {
            return Physics2D.OverlapBox(groundCheckPos.position, groundCheckSize, 0, groundLayer);
        }

        private void UpdateAnimationState()
        {
            if (!IsGrounded())
            {
                State = States.Jump;
            }
            else if (Mathf.Abs(_horizontalMovement) > 0.1f)
            {
                State = States.Run;
            }
            else
            {
                State = States.Idle;
            }
        }

        public bool MinusLive()
        {
            if (lives > 0 && lives <= hearts.Length)
            {
                hearts[lives - 1].sprite = deadHeart;
                lives--;

                // Verificăm dacă a murit definitiv
                if (lives <= 0)
                {
                    GameOver();
                }
                return true;
            }
            return false;
        }

        private void GameOver()
        {
            Debug.Log("Game Over! Resetăm cheile și ne întoarcem la start.");

            // 1. Resetăm cheile la 0
            keysCollected = 0;
            if (keyUIText != null) keyUIText.text = "Keys: 0";

            // 2. Refacem viețile și monedele
            ResetLives();

            // 3. Teleportăm jucătorul la poziția de start
            // Nu folosim SceneManager.LoadScene pentru a nu reseta starea examenelor!
            transform.position = spawnPosition;

            // Opțional: Redă sunetul de spawn
            PlaySpawnSound();
        }

        public Rigidbody2D GetRigidbody()
        {
            return _rigidbody;
        }

        public SpriteRenderer GetSpriteRenderer()
        {
            return _spriteRenderer;
        }

        public void ResetMovement()
        {
            _horizontalMovement = 0f;
            _rigidbody.linearVelocity = Vector2.zero;
            _rigidbody.angularVelocity = 0f;
            _rigidbody.simulated = false;
            _rigidbody.simulated = true;
        }

        public void PlayJumpSound()
        {
            _audioSource.PlayOneShot(jumpSound);
        }

        public void PlaySpawnSound()
        {
            _audioSource.PlayOneShot(spawnSound);
        }

        public void ForceState(States state)
        {
            _animator.SetInteger(RealState, (int)state);
        }

        public bool IsDead()
        {
            return lives <= 0;
        }

        public void ResetLives()
        {
            lives = hearts.Length;
            collectedCoins = 0; // 👈 Această linie resetează monedele la 0
            UpdateCoinUI();

            for (int i = 0; i < hearts.Length; i++)
            {
                hearts[i].sprite = aliveHeart;
            }
        }

        // --- SISTEM MONEDE ---

        public void AddCoins(int amount)
        {
            collectedCoins += amount;
            UpdateCoinUI();
        }

        public bool SpendCoins(int amount)
        {
            if (collectedCoins >= amount)
            {
                collectedCoins -= amount;
                UpdateCoinUI();
                return true; // Plata acceptată
            }
            return false; // Fonduri insuficiente
        }

        public void AddOneLife()
        {
            if (lives < hearts.Length)
            {
                lives++;
                hearts[lives - 1].sprite = aliveHeart; // Face inima roșie la loc
                Debug.Log("Cafea consumată! Vieți: " + lives);
            }
        }

        private void UpdateCoinUI()
        {
            if (coinText != null)
            {
                coinText.text = collectedCoins.ToString();
            }
            else
            {
                Debug.LogWarning("Coin Text nu este asignat în Inspector pe Player!");
            }
        }
    }

    public enum States
    {
        Idle,
        Run,
        Jump
    }
}