using UnityEngine;
using Photon.Pun;
using Photon.Realtime;

public class PhotonManager : MonoBehaviourPunCallbacks
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        PhotonNetwork.ConnectUsingSettings();
    }

    public override void OnConnectedToMaster()
    {
        PhotonNetwork.JoinRandomRoom();
    }

    public override void OnJoinRandomFailed(short returnCode, string message)
    {
        Debug.Log("Failed to join room");
        PhotonNetwork.CreateRoom(null, new RoomOptions {MaxPlayers = 2});
    }
    public override void OnJoinedRoom()
    {
        Debug.Log("successed to join room");
        SpawnPlayer();
    }
    
    void SpawnPlayer()
    {
        Vector3 spawnPosition = new Vector3(Random.Range(-0.5f, 0.5f), 0.0f, Random.Range(-0.5f, 0.5f));
        PhotonNetwork.Instantiate("PlayerPrefab", spawnPosition, Quaternion.identity);
    }
}
