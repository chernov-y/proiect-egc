using System.Collections;
using Camera;
using Enviroment;
using UnityEngine;

namespace Player
{
    public class PlayerRespawn : MonoBehaviour
    {
        [SerializeField] private Vector2 startPoint;
        [SerializeField] private Player player;
        [SerializeField] private float fallThreshold = -10f;
        [SerializeField] private float waitBeforeDrop = 1.0f;
        [SerializeField] private float dropHeight = 5f;
        [SerializeField] private ScreenFader screenFader;

        private Vector2 currentRespawnPoint;
        private bool isRespawning;
        private CameraController cameraController;

        private void Awake()
        {
            cameraController = FindFirstObjectByType<CameraController>();
            currentRespawnPoint = startPoint;
        }

        private void Update()
        {
            if (isRespawning) return;

            if (player.transform.position.y < fallThreshold)
            {
                player.MinusLive();
                if (player.IsDead())
                {
                    StartCoroutine(RespawnFullReset());
                }
                
                else StartCoroutine(RespawnSequence());
            }

            // if (player.IsDead())
            // {
            //     StartCoroutine(RespawnFullReset());
            // }
        }

        public void SetRespawnPoint(Vector2 newPoint)
        {
            currentRespawnPoint = newPoint;
        }

        private IEnumerator RespawnSequence()
        {
            isRespawning = true;
            player.EnableControl = false;

            yield return StartCoroutine(screenFader.FadeIn());

            cameraController.CanFollow = false;
            // cameraController.SetPosition(new Vector3(0, 0, -10f));
            


            yield return new WaitForSeconds(waitBeforeDrop);

            player.PlaySpawnSound();
            player.transform.position = new Vector3(currentRespawnPoint.x, currentRespawnPoint.y, player.transform.position.z) + Vector3.up * dropHeight;

            // cameraController.TeleportToTarget();
            cameraController.TeleportToTargetWithYOffset(-15f);

            player.ResetMovement();
            // player.MinusLive();

            // cameraController.ResetPosition();
            cameraController.CanFollow = false;

            yield return StartCoroutine(screenFader.FadeOut());

            yield return StartCoroutine(WaitUntilGrounded());

            player.ForceState(States.Idle);
            player.PlayJumpSound();
            player.EnableControl = true;
            cameraController.CanFollow = true;

            isRespawning = false;
        }

        private IEnumerator RespawnFullReset()
        {
            isRespawning = true;
            player.EnableControl = false;

            yield return StartCoroutine(screenFader.FadeIn());

            cameraController.CanFollow = false;
            cameraController.SetPosition(new Vector3(0, 0, -10f));

            yield return new WaitForSeconds(waitBeforeDrop);

            player.ResetLives(); // 👈 Сброс всех жизней
            player.PlaySpawnSound();
            player.transform.position = new Vector3(startPoint.x, startPoint.y, player.transform.position.z) + Vector3.up * dropHeight;

            player.ResetMovement();

            cameraController.ResetPosition();
            cameraController.CanFollow = false;

            yield return StartCoroutine(screenFader.FadeOut());

            yield return StartCoroutine(WaitUntilGrounded());

            player.ForceState(States.Idle);
            player.PlayJumpSound();
            player.EnableControl = true;
            cameraController.CanFollow = true;

            isRespawning = false;
        }

        private IEnumerator WaitUntilGrounded()
        {
            while (!player.IsGrounded())
                yield return null;
        }
    }
}
