using System.Linq;
using TMPro;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LobbyManager : NetworkBehaviour
{
    [SerializeField] private TMP_Text statusText;
    [SerializeField] private TMP_Text codeText;
    [SerializeField] private Button readyBtn;
    [SerializeField] private Button startBtn;
    
    [SerializeField] private CharacterDatabase characters;
    [SerializeField] private Button prevCharBtn;
    [SerializeField] private Button nextCharBtn;
    [SerializeField] private Image charPreview;
    [SerializeField] private TMP_Text charNameText;

    private NetworkList<ulong> readyClients;
    private readonly NetworkVariable<int> playerCount = new();

    private void Awake()
    {
        readyClients = new NetworkList<ulong>();
        readyBtn.onClick.AddListener(() => ToggleReadyServerRpc());
        startBtn.onClick.AddListener(StartGame);
        
        prevCharBtn.onClick.AddListener(() => ChangeCharacter(-1));
        nextCharBtn.onClick.AddListener(() => ChangeCharacter(1));
    }

    public override void OnNetworkSpawn()
    {
        readyClients.OnListChanged += _ => Refresh();
        playerCount.OnValueChanged += (_, _) => Refresh();

        if (IsServer)
        {
            playerCount.Value = NetworkManager.ConnectedClientsIds.Count;
            NetworkManager.OnClientConnectedCallback += OnClientConnected;
            NetworkManager.OnClientDisconnectCallback += OnClientDisconnected;
        }

        startBtn.gameObject.SetActive(IsHost);
        codeText.text = IsHost ? "Kod: " + TestRelay.LastJoinCode : "";
        Refresh();
        
        ShowCharacter();
        SetCharacterServerRpc(CharacterSelection.LocalIndex);
    }

    public override void OnNetworkDespawn()
    {
        if (IsServer && NetworkManager != null)
        {
            NetworkManager.OnClientConnectedCallback -= OnClientConnected;
            NetworkManager.OnClientDisconnectCallback -= OnClientDisconnected;
        }
    }

    private void OnClientConnected(ulong id)
        => playerCount.Value = NetworkManager.ConnectedClientsIds.Count;

    private void OnClientDisconnected(ulong id)
    {
        if (readyClients.Contains(id)) readyClients.Remove(id);
        CharacterSelection.Choices.Remove(id);  
        playerCount.Value = NetworkManager.ConnectedClientsIds.Count(c => c != id);
    }

    [ServerRpc(RequireOwnership = false)]
    private void ToggleReadyServerRpc(ServerRpcParams p = default)
    {
        ulong id = p.Receive.SenderClientId;
        if (readyClients.Contains(id)) readyClients.Remove(id);
        else readyClients.Add(id);
    }
    private void ChangeCharacter(int dir)
    {
        if (characters == null || characters.Count == 0) return;
        CharacterSelection.LocalIndex = (CharacterSelection.LocalIndex + dir + characters.Count) % characters.Count;
        ShowCharacter();
        SetCharacterServerRpc(CharacterSelection.LocalIndex);
    }

    private void ShowCharacter()
    {
        if (characters == null || characters.Count == 0) return;
        var entry = characters.characters[CharacterSelection.LocalIndex];
        charPreview.sprite = entry.preview;
        charNameText.text = entry.displayName;
    }

    [ServerRpc(RequireOwnership = false)]
    private void SetCharacterServerRpc(int index, ServerRpcParams p = default)
    {
        Debug.Log($"[Skin] host chose {index} from client {p.Receive.SenderClientId}");
        CharacterSelection.Choices[p.Receive.SenderClientId] = index;
    }

    private void Refresh()
    {
        bool iAmReady = readyClients.Contains(NetworkManager.LocalClientId);
        statusText.text = $"Players: {playerCount.Value}/2   Ready: {readyClients.Count}/{playerCount.Value}";
        readyBtn.GetComponentInChildren<TMP_Text>().text = iAmReady ? "Cancel" : "Ready";
        startBtn.interactable = IsHost && playerCount.Value == 2 && readyClients.Count == 2;
    }

    private void StartGame()
    {
        if (!IsServer || playerCount.Value != 2 || readyClients.Count != 2) return;
        
        if (LobbyHelper.Instance != null) LobbyHelper.Instance.CloseLobby();

        GameManager.CurrentLevel = 0;
        NetworkManager.SceneManager.LoadScene("game", LoadSceneMode.Single);
    }
}