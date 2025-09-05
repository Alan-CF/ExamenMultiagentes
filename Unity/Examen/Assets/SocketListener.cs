using System;
using System.Collections.Concurrent;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using UnityEngine;

public class SocketListener : MonoBehaviour
{
  public static SocketListener Instance { get; private set; }
  public static event System.Action<PositionData> OnPositionReceived;

  private TcpListener tcpListener;
  private Thread listenerThread;
  private ConcurrentQueue<PositionData> positionQueue = new ConcurrentQueue<PositionData>();

  void Awake()
  {
    if (Instance == null)
    {
      Instance = this;
      DontDestroyOnLoad(gameObject);
    }
    else
    {
      Destroy(gameObject);
    }
  }

  void Start()
  {
    listenerThread = new Thread(new ThreadStart(ListenForClients));
    listenerThread.IsBackground = true;
    listenerThread.Start();
  }

  void Update()
  {
    // Process position updates on the main thread
    while (positionQueue.TryDequeue(out PositionData positionData))
    {
      OnPositionReceived?.Invoke(positionData);
    }
  }

  void ListenForClients()
  {
    try
    {
      tcpListener = new TcpListener(IPAddress.Any, 8765); // listen on port 8765
      tcpListener.Start();

      Debug.Log("Server started, waiting for clients...");

      while (true)
      {
        TcpClient client = tcpListener.AcceptTcpClient();
        Debug.Log("Client connected!");

        // Handle client in new thread
        Thread clientThread = new Thread(HandleClientComm);
        clientThread.IsBackground = true;
        clientThread.Start(client);
      }
    }
    catch (Exception ex)
    {
      Debug.LogError("Socket error: " + ex.Message);
    }
  }

  void HandleClientComm(object clientObj)
  {
    TcpClient tcpClient = (TcpClient)clientObj;
    NetworkStream clientStream = tcpClient.GetStream();

    byte[] buffer = new byte[4096];
    StringBuilder sb = new StringBuilder();
    while (true)
    {
      int bytesRead = 0;
      try
      {
        bytesRead = clientStream.Read(buffer, 0, buffer.Length);
      }
      catch
      {
        Debug.Log("Client disconnected.");
        break;
      }

      if (bytesRead == 0)
      {
        Debug.Log("Client disconnected.");
        break;
      }

      string received = Encoding.UTF8.GetString(buffer, 0, bytesRead);
      sb.Append(received);

      string data = sb.ToString();
      int newlineIdx;
      while ((newlineIdx = data.IndexOf('\n')) != -1)
      {
        string jsonLine = data.Substring(0, newlineIdx).Trim();
        if (!string.IsNullOrEmpty(jsonLine))
        {
          try
          {
            // Parse JSON and enqueue position data for main thread processing
            var position = JsonUtility.FromJson<PositionData>(jsonLine);
            positionQueue.Enqueue(position);
            Debug.Log($"Received position: x={position.x}, z={position.z}");
          }
          catch (Exception ex)
          {
            Debug.LogWarning($"Failed to parse JSON: {jsonLine} | Error: {ex.Message}");
          }
        }
        data = data.Substring(newlineIdx + 1);
      }
      sb.Clear();
      sb.Append(data);
    }
    tcpClient.Close();
  }

  void OnApplicationQuit()
  {
    tcpListener?.Stop();
    listenerThread?.Abort();
  }

  [Serializable]
  public class PositionData
  {
    public float x;
    public float z;
  }
}
