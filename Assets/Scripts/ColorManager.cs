using System.Linq;
using UnityEngine;
using Unity.Netcode;
using TMPro;
using System.Collections.Generic;
using System.Collections;

public enum TileColor
{
    RebeccaPurple, HotPink, NavajoWhite, Peru, Grey4
}

public class ColorManager : NetworkBehaviour
{
    //Variable sincronizada con el color seguro de cada ronda
    public NetworkVariable<TileColor> safecolor = new NetworkVariable<TileColor>();

    //Todos los tiles del escenario
    [SerializeField] private List<ColorTile> tiles;
    //Materiales de los colores de los tiles
    [SerializeField] private Material[] colorMaterials;
    //durción de la ronda
    [SerializeField] private float roundDuration = 4;
    //Tiempo entre rondas
    [SerializeField] private float timeBeteewRounds = 3;


    //Diccionario para guardar cuaántos colores de la Tile quedan disponbles
    //Así nos aseguramos de que safa la misma  cantidad de tiles de cada color
    private Dictionary<TileColor, int> availableColors = new();
    //úlimo color seguro que haya salido, para que nunca se repitan dos colores seguidos
    private TileColor lastSafeColor;

    

    [Header("UI")]
    [SerializeField] private TMP_Text safeColorText;
    [SerializeField] private TMP_Text RoundTimeTxt;


    private void Start()
    {
        //Busca el grid con todos los tiles y guardarlos
        TileGrid grid = FindAnyObjectByType<TileGrid>();
        //Guardar todos los tiles que tenga el grid
        tiles = new List<ColorTile>(grid.Tiles);

        //Añadir al diccionario todos los colores y la cantidad de tiles que habrá de cada color (7)
        for (int i = 0; i < 5; i++)
        {
            availableColors.Add((TileColor)i, 7);
        }
        //Actualizar el texto del color seguro cuando cambie le valor
        safecolor.OnValueChanged += UpdateSafeColor;

    }
    //67
    private void Update()
    {
        //solo funciona si el jugador es el host / server
        if (IsServer == false) return;
        //Cuando se pulsa F comienza el juego
        if( Input.GetKeyDown(KeyCode.F))
        {
          RandomizeColor();
          BeginRound(); //Chi Fujieda sempai uwu
        }
    }
  
    void RandomizeColor()
    {
        //Crear un array con todos los colores aleatorios que se irán generando
        TileColor[]randomColors = new TileColor[tiles.Count];
        //Rellenar el array con colores aleatorios
        for (int i = 0; i < randomColors.Length; i++)
        {
            randomColors[i] = GetRandomColor();
        }
        //Sincorinizar los colores con el resto de jugadores
        SyncColorsRpc(randomColors);
    }

    public TileColor RandomColor()
    {
        //Guardar el color actual como último color elegido
        lastSafeColor = safecolor.Value;
        //Elegir color aleatorio
        TileColor randomColor = (TileColor)Random.Range(0, 5);
        //Mientras eliga el último color guardado, vuelve a calcular un color aleatorio
        while(randomColor == lastSafeColor)
        {
            randomColor = (TileColor)Random.Range(0, 5);
        }
        return randomColor;

    }
    

    //Devuelve un color aleatorio para un ColorTile
    public TileColor GetRandomColor()
    {
        TileColor chosenColor = availableColors.ElementAt(Random.Range(0, availableColors.Count)).Key;
        availableColors[chosenColor] -= 1;
        if (availableColors[chosenColor] <= 0)
        {
            availableColors.Remove(chosenColor);
        }
        return chosenColor;
    }
    //se añade al calback OnValueChange de la variable de color
    void UpdateSafeColor(TileColor oldcolor, TileColor newcolor)
    {
        safeColorText.text = newcolor.ToString();
        safeColorText.color = colorMaterials[(int)newcolor].color;

    }
    [Rpc(SendTo.Everyone)]
    void FallTilesRpc()
    {
        //Mirar todas las tiles y tirar las que sean de una color NO SSSSSSSSERGUR0
        foreach(ColorTile tile in tiles)
        {
            //Cada tile que tenga un color no seguro se cae, adioooooos
            if(tile.assignedColor != safecolor.Value)
            {
                tile.Fall();
            }
        }
    }
    //
    void BeginRound()
    {
        safecolor.Value = RandomColor();
        BeginRoundRpc(roundDuration);
    }


    //Sincronizar los colores aleatorios para que todos los jugadores tengan los mismos
    //Los colores calculados se pasan como parámaetro para que todos vean los mismos colores
    [Rpc(SendTo.Everyone)]
    void SyncColorsRpc(TileColor[] randomColors)
    {
        TileColor randomColor;
        int materialIndex = 0;
        //Asignar a cada tile  su color correspondiente calculando por el Server
        for (int i = 0; i < tiles.Count; i++)
        {
            randomColor = randomColors[i];
            //Calcular el indice del array de materiales para este color
            materialIndex = (int)randomColor;
            //Asignar el color y el material de cada tile
            tiles[i].SetupColor(randomColor, colorMaterials[materialIndex]);
        }
    }

    [Rpc(SendTo.Everyone)]
    void BeginRoundRpc(float duration)
    {
        StartCoroutine(RoundTimerCrt(duration));
    }

    IEnumerator RoundTimerCrt(float duration)
    {
        //Cuenta atrás con el tiempo incluido
        while(duration > 0)
        {
            duration -= Time.deltaTime;
            RoundTimeTxt.text = duration.ToString("F2");
            yield return null;
        }
        RoundTimeTxt.text = "0";

        //Cuando acana el tiempo, si es el server, envia el mensaje que caigan los tiles
        if (IsServer == true)
        {
            FallTilesRpc();
            //reducir el tiempo para la ronda sieguiente
            roundDuration -= .2f;
            roundDuration = Mathf.Clamp(roundDuration, 0.5f, 10);
            //Espera el tiempo entre rondas y empieza el siguiente
            yield return new WaitForSecondsRealtime(timeBeteewRounds);
            BeginRound();
        }

    }
}
