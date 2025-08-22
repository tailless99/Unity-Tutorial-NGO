using StarterAssets;
using System;
using System.Xml.Serialization;
using TMPro;
using Unity.Cinemachine;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SocialPlatforms.Impl;

public class PlayerArmatureMover : NetworkBehaviour {
    [SerializeField] private CharacterController cc;
    [SerializeField] private PlayerInput playerInput;
    [SerializeField] private StarterAssetsInputs starterAsset;
    [SerializeField] private ThirdPersonController controller;
    [SerializeField] private Transform playerRoot;

    [SerializeField] private GameObject bombPrefabs;


    private void Awake() {
        cc.enabled = false;
        playerInput.enabled = false;
        starterAsset.enabled = false;
        controller.enabled = false;
    }

    public override void OnNetworkSpawn() {
        base.OnNetworkSpawn();

        if (IsOwner) {
            cc.enabled = true;
            playerInput.enabled = true;
            starterAsset.enabled = true;
            controller.enabled = true;

            var cinemachine = GameObject.Find("PlayerFollowCamera").GetComponent<CinemachineCamera>();
            cinemachine.Target.TrackingTarget = playerRoot;
        }
    }

    private void Update() {
        if (!IsOwner) return;

        if (Input.GetKeyDown(KeyCode.Return)) {
            AddScoreServerRpc();
        }

        if (Input.GetMouseButtonDown(0)) {
            OnAttack();
        }
    }

    void OnAttack() {
        ThrowBombServerRpc();
    }

    [ServerRpc]
    private void ThrowBombServerRpc() {
        Instantiate(bombPrefabs, transform.position, Quaternion.identity);
    }

    [ServerRpc]
    private void AddScoreServerRpc() {
        ScoreManager.Instance.AddScore();
    }
}