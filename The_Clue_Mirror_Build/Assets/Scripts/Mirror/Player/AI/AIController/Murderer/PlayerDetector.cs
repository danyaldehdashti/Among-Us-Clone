using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace AI.Murderer
{
    public class PlayerDetector : MonoBehaviour
    {

        private List<GameObject> _playersInRadius = new List<GameObject>();
        private bool _checkForNearbyPlayers;

        [SerializeField]
        private GameObject _myParentGameObject;
        private MurdererController _murdererController;
        [SerializeField]
        private CircleCollider2D _circleCollider;
        /// <summary>
        /// Magic Number Warning, Dragged from unity
        /// </summary>
        private readonly int _shadowCasterLayer = 14;
        /// <summary>
        /// Magic Number Warning, Dragged From Unity
        /// </summary>
        private readonly int _playersLayer = 7;
        [Header("Layer Mask For Detection")]
        [SerializeField] private LayerMask _layerMask;

        public bool Pursuit { get; set; }
        public GameObject CurrentTarget { get; set; }
        public void Initialize(MurdererController murdererController) => _murdererController = murdererController;

        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (collision.CompareTag("Player"))
            {

                PlayerBehaviour tempTarget = collision.GetComponentInParent<PlayerBehaviour>();
                var targetRole = collision.GetComponentInParent<RoleHandlerBehaviour>();
                var targetDeath = collision.GetComponentInParent<DeathBehaviour>();
                if (targetRole.IsMurderer) return;

                if (_playersInRadius.Contains(tempTarget.gameObject)) return;
                _playersInRadius.Add(tempTarget.gameObject);
                if (_playersInRadius.Count == 1)
                {
                    CurrentTarget = tempTarget.gameObject;
                    _murdererController.KillTarget = CurrentTarget;
                    _murdererController.KillTargetDeathBehaviour = targetDeath;
                    Pursuit = true;
                    
                    _checkForNearbyPlayers = false;
                }
                else if (_playersInRadius.Count > 1)
                {
                    _checkForNearbyPlayers = true;
                }
            }
        }
        private void OnTriggerExit2D(Collider2D collision)
        {
            if (collision.CompareTag("Player"))
            {
                var tempTarget = collision.gameObject;
                if (!_playersInRadius.Contains(tempTarget.gameObject)) return;
                _playersInRadius.Remove(tempTarget.gameObject);
                if (_playersInRadius.Count == 1)
                {
                    CurrentTarget = _playersInRadius[0];
                    _murdererController.KillTarget = CurrentTarget;
                    _murdererController.KillTargetDeathBehaviour = CurrentTarget.GetComponent<DeathBehaviour>();
                    Pursuit = true;
                    _checkForNearbyPlayers = false;
                }
                else if (_playersInRadius.Count > 1)
                {
                    _checkForNearbyPlayers = true;
                }
                else if (_playersInRadius.Count == 0)
                {
                    CurrentTarget = null;
                    _murdererController.KillTarget = CurrentTarget;
                    
                }
            }
        }
        private void Update()
        {
            if (!_checkForNearbyPlayers) return;
            bool shouldHaltPursuit = false;
            foreach (var player in _playersInRadius)
            {
                if (player == CurrentTarget) continue;

                var directionalVector = player.transform.position - transform.position;

                RaycastHit2D[] hits = new RaycastHit2D[10];
                var contactFilter = new ContactFilter2D { layerMask = _layerMask };
                int sizeOfHits = Physics2D.Raycast(transform.position, directionalVector, contactFilter, hits, _circleCollider.radius);
                Array.Sort(hits, (x, y) => x.distance.CompareTo(y.distance));
                var rayCastHits = new List<RaycastHit2D>();
                foreach (var raycastHit in hits)
                {
                    if (raycastHit.collider != null)
                    {
                        if (raycastHit.collider.gameObject == _myParentGameObject) continue;
                        if (raycastHit.collider.transform.IsChildOf(_myParentGameObject.transform)) continue;
                        rayCastHits.Add(raycastHit);
                    }

                }
                bool hitShadowCasterBeforeTarget = false;
                var distanceToPlayer = Vector3.Distance(transform.position, player.transform.position);
                for (int i = 0; i < rayCastHits.Count; i++)
                {
                    if (rayCastHits[i].transform.gameObject.layer == _shadowCasterLayer)
                    {
                        var distanceToShadowCaster = Vector3.Distance(rayCastHits[i].point,
                            transform.position);
                        if (distanceToShadowCaster < distanceToPlayer)
                        {
                            hitShadowCasterBeforeTarget = true;
                            break;
                        }

                    }
                }
                if (hitShadowCasterBeforeTarget)
                {
                    shouldHaltPursuit = true;
                    break;
                }


            }
            Pursuit = !shouldHaltPursuit;

        }

    }
}