using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace DungeonBetweenWorlds.Controladores
{
    public class TopDownCharacterController : MonoBehaviour
    {
        [Header("Ajustes de Movimiento")]
        public float speed = 5f;
        public float gridSize = 1f; // Tamaño de la celda (1 para tiles estándar)

        [Header("Colisiones")]
        public LayerMask obstacleLayer; // Capa de paredes/objetos

        private Animator animator;
        private bool isMoving;
        private Vector2 input;

        private void Start()
        {
            animator = GetComponent<Animator>();
        }

        private void Update()
        {
            if (!isMoving)
            {
                input = Vector2.zero;

                if (Input.GetKey(KeyCode.A))
                {
                    input.x = -1;
                    animator.SetInteger("Direction", 3);
                }
                else if (Input.GetKey(KeyCode.D))
                {
                    input.x = 1;
                    animator.SetInteger("Direction", 2);
                }
                else if (Input.GetKey(KeyCode.W))
                {
                    input.y = 1;
                    animator.SetInteger("Direction", 1);
                }
                else if (Input.GetKey(KeyCode.S))
                {
                    input.y = -1;
                    animator.SetInteger("Direction", 0);
                }

                if (input != Vector2.zero)
                {
                    var targetPos = transform.position;
                    targetPos.x += input.x * gridSize;
                    targetPos.y += input.y * gridSize;

                    if (IsWalkable(targetPos))
                    {
                        StartCoroutine(Move(targetPos));
                    }
                }
            }
            animator.SetBool("IsMoving", isMoving);
        }

        private bool IsWalkable(Vector3 targetPos)
        {
            return Physics2D.OverlapCircle(targetPos, 0.2f, obstacleLayer) == null;
        }

        IEnumerator Move(Vector3 targetPos)
        {
            isMoving = true;
            while ((targetPos - transform.position).sqrMagnitude > Mathf.Epsilon)
            {
                transform.position = Vector3.MoveTowards(transform.position, targetPos, speed * Time.deltaTime);
                yield return null;
            }
            transform.position = targetPos;
            isMoving = false;
        }
    }
}