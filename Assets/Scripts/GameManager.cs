using UnityEngine;
using System.Collections.Generic;
using Unity.Netcode;
using TMPro;

public class GameManager : MonoBehaviour
{
    //lista con todos los jugadores activos de la partida
    [SerializeField] private List<BasicNetworkPlayer> remainingPlayers = new();
    [SerializeField] private Canvas endScreenCanvas;
    [SerializeField] private TMP_Text endgameTxt;
    void Start()
    {
        //lo desactivamos al inciio por si acaso
        endScreenCanvas.enabled = false;
    }

    public void AddPlayer(BasicNetworkPlayer newPlayer)
    {
        if (remainingPlayers.Contains(newPlayer) == false)
        {
            remainingPlayers.Add(newPlayer);
        }
    }

    void EliminatePlayer(BasicNetworkPlayer player)
    {
        if (remainingPlayers.Contains(player) == true)
        {
            remainingPlayers.Remove(player);
            CheckRemainingPlayers();
        }
    }

    void CheckRemainingPlayers()
    {
        if (remainingPlayers.Count == 1)
        {

        }
        //si no queda ninguno, no gana anadie
        else if (remainingPlayers.Count <= 0)
        {

        }
    }

    private void OnTriggerEnter(Collider other)
    {
        //intenta acceder a un componente basicnetworkplayer en el que el objeto entra, si lo encuentra el if se cumple y se accede a ese componente con la variable player
        // o sea, solo accede al objeto que ha entrado si tiene el basicnetworkplayer
        if (other.TryGetComponent(out BasicNetworkPlayer player))
        {
            if (NetworkManager.Singleton.IsServer == true)
            {
                EliminatePlayer(player);
            }
            //si el objeto que se ha caido lo controlamos, somos malisimos y  hemos perdido
            if (player.IsOwner == true)
            {
                Lose(player);
            }

            //sistema infalible anti cheat
            player.gameObject.SetActive(false);
        }
    }

    void Lose(BasicNetworkPlayer player)
    {

        endScreenCanvas.enabled = true;
    }
}